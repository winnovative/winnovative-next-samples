using Microsoft.AspNetCore.Http;

namespace Winnovative_Next_AspNetDemo.Models.RTF_to_PDF
{
    public class RTF_to_Markdown_ViewModel
    {
        public string RtfFileUrl { get; set; }
        public IFormFile RtfFile { get; set; }

        public string ImageMode { get; set; } = "None";
    }
}