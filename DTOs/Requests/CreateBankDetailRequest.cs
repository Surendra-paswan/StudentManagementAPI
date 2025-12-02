namespace StudentManagementAPI.DTOs.Requests
{
    public class CreateBankDetailRequest
    {
        public string AccountHolderName { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
    }
}
