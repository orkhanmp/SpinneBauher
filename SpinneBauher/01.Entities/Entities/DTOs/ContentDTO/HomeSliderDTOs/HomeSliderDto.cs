using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs.ContentDTO.HomeSliderDTOs
{
    public class HomeSliderDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Heading { get; set; }
        public string ButtonText { get; set; }
        public string ButtonUrl { get; set; }
        public string ImageUrl { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
