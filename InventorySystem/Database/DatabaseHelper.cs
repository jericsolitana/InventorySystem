using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace InventorySystem.Database
{
    public static class DatabaseHelper
    {
        private static string dbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "inventory.db");

        public static string ConnectionString =>
            $"Data Source={dbPath};Version=3;";

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
                SQLiteConnection.CreateFile(dbPath);

            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    PRAGMA foreign_keys = ON;

                    CREATE TABLE IF NOT EXISTS Users (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username    TEXT NOT NULL UNIQUE,
                        Password    TEXT NOT NULL,
                        Role        TEXT NOT NULL CHECK(Role IN ('Admin','Staff')),
                        CreatedAt   TEXT DEFAULT (datetime('now'))
                    );

                    CREATE TABLE IF NOT EXISTS Categories (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name        TEXT NOT NULL UNIQUE,
                        Description TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Products (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name        TEXT NOT NULL,
                        CategoryId  INTEGER NOT NULL,
                        Price       REAL NOT NULL,
                        Stock       INTEGER NOT NULL DEFAULT 0,
                        Reorder     INTEGER NOT NULL DEFAULT 5,
                        Barcode     TEXT,
                        CreatedAt   TEXT DEFAULT (datetime('now')),
                        FOREIGN KEY(CategoryId) REFERENCES Categories(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Sales (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId      INTEGER NOT NULL,
                        TotalAmount REAL NOT NULL,
                        Discount    REAL DEFAULT 0,
                        SaleDate    TEXT DEFAULT (datetime('now')),
                        FOREIGN KEY(UserId) REFERENCES Users(Id)
                    );

                    CREATE TABLE IF NOT EXISTS SaleItems (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        SaleId      INTEGER NOT NULL,
                        ProductId   INTEGER NOT NULL,
                        Quantity    INTEGER NOT NULL,
                        UnitPrice   REAL NOT NULL,
                        FOREIGN KEY(SaleId) REFERENCES Sales(Id),
                        FOREIGN KEY(ProductId) REFERENCES Products(Id)
                    );

                    INSERT OR IGNORE INTO Users (Username, Password, Role)
                    VALUES ('admin', 'admin123', 'Admin');

                    INSERT OR IGNORE INTO Categories (Name, Description)
                    VALUES ('General', 'General items');
                ";

                using (var cmd = new SQLiteCommand(sql, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        public static int ExecuteNonQuery(string sql, SQLiteParameter[] parameters = null)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable ExecuteQuery(string sql, SQLiteParameter[] parameters = null)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    var dt = new DataTable();
                    using (var adapter = new SQLiteDataAdapter(cmd))
                        adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public static object ExecuteScalar(string sql, SQLiteParameter[] parameters = null)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}