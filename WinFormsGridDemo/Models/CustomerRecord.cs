using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsGridDemo.Models
{
    internal sealed class CustomerRecord
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal TotalInvoice { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal Balance => TotalInvoice - TotalPayment;
        public bool IsActive { get; set; } = true;
    }

    internal sealed class InvoiceRecord
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
    }

    internal sealed class PaymentRecord
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
    }

    internal sealed class TransactionRecord
    {
        public DateTime Date { get; set; }
        public string Type { get; set; } = string.Empty;
        public decimal Debt { get; set; }   // Fatura tutarı (+ borç)
        public decimal Credit { get; set; } // Ödeme tutarı (+ alacak)
        public DateTime? DueDate { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
