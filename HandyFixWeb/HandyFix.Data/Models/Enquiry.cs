using System;
using System.Collections.Generic;

namespace HandyFix.Data.Models
{
    public class Enquiry
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Postcode { get; set; } // За филтриране по райони в Лондон
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Връзка с Identity потребителя, ако клиентът реши да си направи профил при плащане
        public string UserId { get; set; }

        public ICollection<EnquiryPhoto> Photos { get; set; } = new List<EnquiryPhoto>();
    }

    public class EnquiryPhoto
    {
        public int Id { get; set; }
        public string FilePath { get; set; } // Път към Azure Blob или локална папка
        public int EnquiryId { get; set; }
        public Enquiry Enquiry { get; set; }
    }
}