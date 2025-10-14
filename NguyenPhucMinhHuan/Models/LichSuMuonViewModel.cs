using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NguyenPhucMinhHuan.Models
{
    public class LichSuMuonViewModel
    {
        public int Stt { get; set; }
        public string TenSach { get; set; }
        public DateTime NgayMuon { get; set; }
        public DateTime? NgayTra { get; set; }
    }
}