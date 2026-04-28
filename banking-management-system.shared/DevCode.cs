using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace banking_management_system.shared
{
    public static class DevCode
    {
        public static bool IsValidPageNo(this int pageNo)
        {
            if (pageNo <= 0) return false;
            return true;
        }

        public static bool IsValidPageSize(this int pageSize)
        {
            if (pageSize <= 0) return false;
            return true;
        }

        public static int CalculatePageCount(this int totalAccountCount , int pageSize)
        {
            int pageCount = totalAccountCount / pageSize;
            if(totalAccountCount % pageSize > 0)
                pageCount++;

            return pageCount;
        }
    }
}
