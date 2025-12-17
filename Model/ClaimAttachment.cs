using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Office_Expenses
{
    public class ClaimAttachment
    {
        public int Id;
        int ClaimId;
        public string FilePath;

        public ClaimAttachment(int id, int claimId, string filePath)
        {
            Id = id;
            ClaimId = claimId;
            FilePath = filePath;
        }
        public ClaimAttachment(int id, int claimId)
        {
            Id = id;
            ClaimId = claimId;
            //FilePath = filePath;
        }
    }
}
