// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE FOR THE WORLD
// -------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using ExamsBot.Brokers.DateTimes;

namespace ExamsBot.Services.Foundations.LoginCodes
{
    /// <summary>
    /// Keeps the codes in memory only: they live for a few minutes, work once,
    /// and are all gone when the application restarts.
    /// </summary>
    public class LoginCodeService : ILoginCodeService
    {
        public static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(5);
        public static readonly TimeSpan BlockDuration = TimeSpan.FromMinutes(10);
        public const int MaxFailedAttempts = 5;

        private readonly IDateTimeBroker dateTimeBroker;
        private readonly object syncRoot = new object();

        private readonly Dictionary<string, IssuedCode> codes =
            new Dictionary<string, IssuedCode>();

        private readonly Dictionary<string, FailedAttempts> failedAttemptsByClient =
            new Dictionary<string, FailedAttempts>();

        public LoginCodeService(IDateTimeBroker dateTimeBroker)
        {
            this.dateTimeBroker = dateTimeBroker;
        }

        public string IssueCode(Guid userId)
        {
            DateTimeOffset now = this.dateTimeBroker.GetCurrentDateTime();

            lock (this.syncRoot)
            {
                RemoveExpired(now);

                foreach (string oldCode in this.codes
                    .Where(pair => pair.Value.UserId == userId)
                    .Select(pair => pair.Key)
                    .ToList())
                {
                    this.codes.Remove(oldCode);
                }

                string code;

                do
                {
                    code = RandomNumberGenerator.GetInt32(10000000, 100000000).ToString();
                }
                while (this.codes.ContainsKey(code));

                this.codes[code] = new IssuedCode
                {
                    UserId = userId,
                    ExpiresAt = now.Add(CodeLifetime)
                };

                return code;
            }
        }

        public LoginCodeResult RedeemCode(string code, string clientKey, out Guid userId)
        {
            DateTimeOffset now = this.dateTimeBroker.GetCurrentDateTime();
            string client = clientKey ?? string.Empty;
            string normalizedCode = (code ?? string.Empty).Trim();
            userId = default;

            lock (this.syncRoot)
            {
                RemoveExpired(now);

                if (this.failedAttemptsByClient.TryGetValue(client, out FailedAttempts failed) &&
                    failed.Count >= MaxFailedAttempts)
                {
                    return LoginCodeResult.Blocked;
                }

                if (!this.codes.TryGetValue(normalizedCode, out IssuedCode issued))
                {
                    failed ??= new FailedAttempts();
                    failed.Count++;
                    failed.ForgetAt = now.Add(BlockDuration);
                    this.failedAttemptsByClient[client] = failed;

                    return LoginCodeResult.Invalid;
                }

                // A code works exactly once
                this.codes.Remove(normalizedCode);
                this.failedAttemptsByClient.Remove(client);
                userId = issued.UserId;

                return LoginCodeResult.Success;
            }
        }

        private void RemoveExpired(DateTimeOffset now)
        {
            foreach (string code in this.codes
                .Where(pair => pair.Value.ExpiresAt <= now)
                .Select(pair => pair.Key)
                .ToList())
            {
                this.codes.Remove(code);
            }

            foreach (string client in this.failedAttemptsByClient
                .Where(pair => pair.Value.ForgetAt <= now)
                .Select(pair => pair.Key)
                .ToList())
            {
                this.failedAttemptsByClient.Remove(client);
            }
        }

        private sealed class IssuedCode
        {
            public Guid UserId { get; set; }
            public DateTimeOffset ExpiresAt { get; set; }
        }

        private sealed class FailedAttempts
        {
            public int Count { get; set; }
            public DateTimeOffset ForgetAt { get; set; }
        }
    }
}
