using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Entities.Business
{
    public class Branch
    {
        public int Id { get; set; }
        public int? ParentBranchId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }
        public int ManagerId { get; set; }
        public bool Active { get; set; }
        public DateTime CreationDate { get; set; }
        public virtual Branch? ParentBranch { get; set; }
        public virtual List<Branch>? SubBranches { get; set; }
        public string Icon { get; set; }
    }
}
