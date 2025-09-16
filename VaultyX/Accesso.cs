using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using LiteDB;

namespace VaultyX
{
    internal class Accesso
    {
        private static string dbPath = @"VaultyX.db";

        public class Utente
        {
            public int Id { get; set; }
            public string Username { get; set; }
            public string PasswordHash { get; set; }
        }

        public static bool VerificaAccesso(string user, string pass)
        {
            using (var db = new LiteDatabase(dbPath))
            {
                var col = db.GetCollection<Utente>("utenti");
                var utente = col.FindOne(u => u.Username == user);

                if (utente == null)
                    return false;

                string hashInserito = ComputeHash(pass);
                return utente.PasswordHash == hashInserito;
            }
        }

        public static bool RegistraUtente(string user, string pass)
        {
            using (var db = new LiteDatabase(dbPath))
            {
                var col = db.GetCollection<Utente>("utenti");

                if (col.Exists(u => u.Username == user))
                    return false;

                var nuovoUtente = new Utente
                {
                    Username = user,
                    PasswordHash = ComputeHash(pass)
                };

                col.Insert(nuovoUtente);
                return true;
            }
        }

        private static string ComputeHash(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}