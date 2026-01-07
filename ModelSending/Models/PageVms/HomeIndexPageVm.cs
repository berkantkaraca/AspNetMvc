using ModelSending.Models.Entities;

namespace ModelSending.Models.PageVms
{
    public class HomeIndexPageVm
    {
        public List<Category> Categories { get; set; }
        public List<Product> Products { get; set; }
    }
}
