using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    public class TinhTong
    {
        public int TinhTongCacSo(int[] arr)
        {
            if (arr == null || arr.Length == 0) 
                return 0; // Trả về 0 nếu mảng rỗng hoặc null
            int sum = 0;
            foreach (int i in arr)
            {
                sum += i;
            }
            return sum;
        }
    }
}
