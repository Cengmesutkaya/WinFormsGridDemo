namespace WinFormsGridDemo.Models
{

    public sealed class AccountRecord
    {
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
    }

}
