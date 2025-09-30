using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SubscriptionCustomer : BaseEntity
    {
        private DateTime startDate;

        public DateTime StartDate { get => startDate; set => startDate = value; }
    }
}
