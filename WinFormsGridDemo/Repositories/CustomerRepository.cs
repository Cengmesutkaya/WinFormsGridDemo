using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using WinFormsGridDemo.Models;

namespace WinFormsGridDemo.Repositories
{
    internal sealed class DuplicateInvoiceException : Exception
    {
        public DuplicateInvoiceException(string message) : base(message)
        {
        }
    }

    internal sealed class CustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string dbFileName = "cari_otomasyon.db")
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dbFileName);
            _connectionString = $"Data Source={dbPath}";
        }

        private SqliteConnection CreateConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }
            return connection;
        }

        public void InitializeDatabase()
        {
            using (var connection = CreateConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Customers (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Code TEXT NOT NULL,
                        Title TEXT NOT NULL,
                        IsActive INTEGER NOT NULL DEFAULT 1
                    );

                    CREATE TABLE IF NOT EXISTS Invoices (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CustomerId INTEGER NOT NULL,
                        InvoiceDate TEXT NOT NULL,
                        Amount REAL NOT NULL,
                        DueDate TEXT NOT NULL,
                        FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Payments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CustomerId INTEGER NOT NULL,
                        PaymentDate TEXT NOT NULL,
                        Amount REAL NOT NULL,
                        FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
                    );";
                cmd.ExecuteNonQuery();
            }
        }

        public List<CustomerRecord> GetAllCustomers()
        {
            var customers = new List<CustomerRecord>();
            using (var connection = CreateConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        c.Id,
                        c.Code,
                        c.Title,
                        c.IsActive,
                        COALESCE((SELECT SUM(i.Amount) FROM Invoices i WHERE i.CustomerId = c.Id), 0) AS TotalInvoice,
                        COALESCE((SELECT SUM(p.Amount) FROM Payments p WHERE p.CustomerId = c.Id), 0) AS TotalPayment
                    FROM Customers c
                    ORDER BY c.Id;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new CustomerRecord
                        {
                            Id = reader.GetInt32(0),
                            Code = reader.GetString(1),
                            Title = reader.GetString(2),
                            IsActive = reader.GetInt32(3) == 1,
                            TotalInvoice = Convert.ToDecimal(reader.GetDouble(4)),
                            TotalPayment = Convert.ToDecimal(reader.GetDouble(5))
                        });
                    }
                }
            }
            return customers;
        }

        public int InsertCustomer(string code, string title)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Müşteri kodu boş olamaz.", nameof(code));
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Müşteri ünvanı boş olamaz.", nameof(title));

            using (var connection = CreateConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO Customers (Code, Title, IsActive)
                    VALUES ($code, $title, 1);
                    SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$code", code.Trim());
                cmd.Parameters.AddWithValue("$title", title.Trim());
                object? result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        public int InsertInvoice(InvoiceRecord invoice)
        {
            if (invoice == null) throw new ArgumentNullException(nameof(invoice));
            if (invoice.CustomerId <= 0) throw new ArgumentException("Geçerli bir müşteri seçilmelidir.");
            if (invoice.Amount <= 0) throw new ArgumentException("Fatura tutarı 0'dan büyük olmalıdır.");

            string invoiceDateStr = invoice.InvoiceDate.Date.ToString("yyyy-MM-dd");
            string dueDateStr = invoice.DueDate.Date.ToString("yyyy-MM-dd");
            double amountDouble = Convert.ToDouble(invoice.Amount);

            using (var connection = CreateConnection())
            {
                // Aynı müşteriye aynı gün aynı tutarla ikinci fatura kontrolü
                using (var checkCmd = connection.CreateCommand())
                {
                    checkCmd.CommandText = @"
                        SELECT COUNT(1)
                        FROM Invoices
                        WHERE CustomerId = $customerId
                          AND InvoiceDate = $invoiceDate
                          AND Amount = $amount;";
                    checkCmd.Parameters.AddWithValue("$customerId", invoice.CustomerId);
                    checkCmd.Parameters.AddWithValue("$invoiceDate", invoiceDateStr);
                    checkCmd.Parameters.AddWithValue("$amount", amountDouble);

                    long existingCount = Convert.ToInt64(checkCmd.ExecuteScalar());
                    if (existingCount > 0)
                    {
                        throw new DuplicateInvoiceException("Bu müşteriye aynı gün ve aynı tutarla zaten bir fatura girilmiş.");
                    }
                }

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO Invoices (CustomerId, InvoiceDate, Amount, DueDate)
                        VALUES ($customerId, $invoiceDate, $amount, $dueDate);
                        SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("$customerId", invoice.CustomerId);
                    cmd.Parameters.AddWithValue("$invoiceDate", invoiceDateStr);
                    cmd.Parameters.AddWithValue("$amount", amountDouble);
                    cmd.Parameters.AddWithValue("$dueDate", dueDateStr);

                    object? result = cmd.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
        }

        public int InsertPayment(PaymentRecord payment)
        {
            if (payment == null) throw new ArgumentNullException(nameof(payment));
            if (payment.CustomerId <= 0) throw new ArgumentException("Geçerli bir müşteri seçilmelidir.");
            if (payment.Amount <= 0) throw new ArgumentException("Ödeme tutarı 0'dan büyük olmalıdır.");

            string paymentDateStr = payment.PaymentDate.Date.ToString("yyyy-MM-dd");
            double amountDouble = Convert.ToDouble(payment.Amount);

            using (var connection = CreateConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO Payments (CustomerId, PaymentDate, Amount)
                    VALUES ($customerId, $paymentDate, $amount);
                    SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$customerId", payment.CustomerId);
                cmd.Parameters.AddWithValue("$paymentDate", paymentDateStr);
                cmd.Parameters.AddWithValue("$amount", amountDouble);

                object? result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        public List<TransactionRecord> GetCustomerTransactions(int customerId)
        {
            var list = new List<TransactionRecord>();
            if (customerId <= 0) return list;

            using (var connection = CreateConnection())
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT Date, Type, Debt, Credit, DueDate, Description
                    FROM (
                        SELECT
                            InvoiceDate AS Date,
                            'Fatura' AS Type,
                            Amount AS Debt,
                            0 AS Credit,
                            DueDate AS DueDate,
                            'Fatura' AS Description
                        FROM Invoices
                        WHERE CustomerId = $customerId

                        UNION ALL

                        SELECT
                            PaymentDate AS Date,
                            'Ödeme' AS Type,
                            0 AS Debt,
                            Amount AS Credit,
                            NULL AS DueDate,
                            'Tahsilat/Ödeme' AS Description
                        FROM Payments
                        WHERE CustomerId = $customerId
                    )
                    ORDER BY Date ASC, Type ASC, DueDate ASC;";
                cmd.Parameters.AddWithValue("$customerId", customerId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime date = DateTime.Parse(reader.GetString(0));
                        string type = reader.GetString(1);
                        decimal debt = Convert.ToDecimal(reader.GetDouble(2));
                        decimal credit = Convert.ToDecimal(reader.GetDouble(3));
                        DateTime? dueDate = null;
                        if (!reader.IsDBNull(4))
                        {
                            dueDate = DateTime.Parse(reader.GetString(4));
                        }
                        string description = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);

                        list.Add(new TransactionRecord
                        {
                            Date = date,
                            Type = type,
                            Debt = debt,
                            Credit = credit,
                            DueDate = dueDate,
                            Description = description
                        });
                    }
                }
            }

            return list;
        }
    }
}
