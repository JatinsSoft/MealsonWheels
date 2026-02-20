using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WC.Shared.DTO.Files
{
    public class UploadFilesResultDto
    {
        public List<string> UploadedFiles = new List<string>();
        public List<string> FailedFiles = new List<string>();
    }
}
