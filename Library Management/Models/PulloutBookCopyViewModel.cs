namespace Library_Management.Models
{
    public class PulloutBookCopyViewModel
    {
        public Guid CopyId { get; set; }             // Which copy is being pulled out
        public string PulloutReason { get; set; }    // Reason entered by librarian
    }
}
