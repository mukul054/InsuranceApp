using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Entities
{
    public class InsuredDetail
    {
        public int Id { get; set; }
        public string PolicyNo { get; set; }
        public string InsuredName { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string Address { get; set; }
        public DateTime DateOfLoss { get; set; }
        public string State { get; set; }
        public string City { get; set; }
    }
}
