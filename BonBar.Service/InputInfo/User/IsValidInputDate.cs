using BonBar.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BonBar.Service
{
    public class IsValidInputDate
    {
        private bool IsValidYaer(string yaer)
        {
            if (string.IsNullOrEmpty(yaer))
                return false;
            return true;
        }
        private bool IsValidMonth(string month)
        {
            if (string.IsNullOrEmpty(month))
                return false;
            return true;
        }
        private bool IsValidDay(string day)
        {
            if (string.IsNullOrEmpty(day))
                return false;
            return true;
        }
        public OperationResult IsValidDate(string year, string month, string day)
        {
            if (!IsValidYaer(year))
                return OperationResult.Failed(Mesages.CanNotInputYearNull);
            if (!IsValidMonth(month))
                return OperationResult.Failed(Mesages.CanNotInputMonthNull);
            if (!IsValidDay(day))
                return OperationResult.Failed(Mesages.CanNotInputDayNull);
            return OperationResult.Success(Mesages.InputDateIsSuccess);
        }
    }
}
