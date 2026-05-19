using System.Collections.Generic;
using System.Linq;
using KhuatHuyMinh.Models;

namespace KhuatHuyMinh.Repositories
{
    public class MockProductRepository : IProductRepository
    {
        private readonly List<Product> _products;
        
        public MockProductRepository()
        {
            // Tạo một số dữ liệu mẫu phong phú và thực tế
            _products = new List<Product>
            {
                new Product 
                { 
                    Id = 1, 
                    Name = "MacBook Pro M3 Pro 14\"", 
                    Price = 45990000, 
                    Description = "MacBook Pro M3 Pro (18GB Unified Memory, 512GB SSD) - Siêu phẩm màn hình Liquid Retina XDR 14.2 inch, tần số quét 120Hz mượt mà. Chip M3 Pro hủy diệt mọi tác vụ đồ họa và lập trình chuyên nghiệp.", 
                    CategoryId = 1,
                    ImageUrl = "https://picsum.photos/id/0/600/400",
                    ImageUrls = new List<string> { "https://picsum.photos/id/1/600/400", "https://picsum.photos/id/2/600/400", "https://picsum.photos/id/3/600/400" }
                },
                new Product 
                { 
                    Id = 2, 
                    Name = "Laptop Gaming ASUS ROG Strix G16", 
                    Price = 34490000, 
                    Description = "ASUS ROG Strix G16 (Intel Core i7-13650HX, 16GB RAM, 512GB SSD, GeForce RTX 4060) - Chiến binh Gaming sở hữu màn hình 16 inch 165Hz FHD+ chuẩn màu. Tản nhiệt 3 quạt siêu mát cân tốt mọi game AAA.", 
                    CategoryId = 1,
                    ImageUrl = "https://picsum.photos/id/48/600/400",
                    ImageUrls = new List<string> { "https://picsum.photos/id/30/600/400", "https://picsum.photos/id/20/600/400" }
                },
                new Product 
                { 
                    Id = 3, 
                    Name = "Laptop Doanh Nhân Dell XPS 15 9530", 
                    Price = 49990000, 
                    Description = "Dell XPS 15 9530 (Core i9-13900H, 32GB DDR5, 1TB SSD, RTX 4070) - Đỉnh cao hoàn thiện nhôm nguyên khối kết hợp sợi Carbon. Màn hình InfinityEdge OLED 3.5K cảm ứng tràn viền siêu thực.", 
                    CategoryId = 1,
                    ImageUrl = "https://picsum.photos/id/119/600/400",
                    ImageUrls = new List<string> { "https://picsum.photos/id/180/600/400", "https://picsum.photos/id/60/600/400" }
                },
                new Product 
                { 
                    Id = 4, 
                    Name = "PC Gaming MinhShop Vanguard", 
                    Price = 28990000, 
                    Description = "Cấu hình PC Gaming tối ưu hiệu năng: Core i5-13400F, RAM 16GB DDR5, SSD 500GB NVMe, VGA GeForce RTX 4060 Ti 8GB. Vỏ case kính cường lực kèm bộ tản nhiệt nước AIO Aura RGB lộng lẫy.", 
                    CategoryId = 2,
                    ImageUrl = "https://picsum.photos/id/201/600/400",
                    ImageUrls = new List<string> { "https://picsum.photos/id/160/600/400", "https://picsum.photos/id/250/600/400" }
                },
                new Product 
                { 
                    Id = 5, 
                    Name = "Apple iMac M3 24\" All-in-One", 
                    Price = 36990000, 
                    Description = "iMac 24 inch M3 thế hệ mới (8-Core CPU, 10-Core GPU, 8GB RAM, 256GB SSD) - Máy tính All-in-One mỏng nhẹ đầy màu sắc. Màn hình Retina 4.5K sống động kết hợp bàn phím Magic Keyboard tích hợp Touch ID.", 
                    CategoryId = 2,
                    ImageUrl = "https://picsum.photos/id/9/600/400",
                    ImageUrls = new List<string> { "https://picsum.photos/id/60/600/400", "https://picsum.photos/id/20/600/400" }
                },
                new Product 
                { 
                    Id = 6, 
                    Name = "Bàn phím cơ Keychron Q1 Pro Custom", 
                    Price = 4250000, 
                    Description = "Bàn phím cơ Custom không dây Keychron Q1 Pro vỏ nhôm CNC nguyên khối. Thiết kế Gasket Mount 75% siêu đầm, Switch Gateron Banana hotswap lực nhấn êm ái cùng keycap KSA Profile cao cấp.", 
                    CategoryId = 3,
                    ImageUrl = "https://picsum.photos/id/160/600/400",
                    ImageUrls = new List<string> { "https://picsum.photos/id/180/600/400", "https://picsum.photos/id/190/600/400" }
                },
                new Product 
                { 
                    Id = 7, 
                    Name = "Chuột Công Thái Học Logitech MX Master 3S", 
                    Price = 2490000, 
                    Description = "Logitech MX Master 3S Graphite - Chuột không dây chuyên nghiệp cho lập trình viên và designer. Nút bấm Silent clicks chống ồn, bánh xe cuộn MagSpeed siêu tốc bằng thép và cảm biến 8000 DPI.", 
                    CategoryId = 3,
                    ImageUrl = "https://picsum.photos/id/3/600/400",
                    ImageUrls = new List<string> { "https://picsum.photos/id/4/600/400", "https://picsum.photos/id/5/600/400" }
                },
                new Product 
                { 
                    Id = 8, 
                    Name = "Tai Nghe Không Dây Razer BlackShark V2 Pro", 
                    Price = 3890000, 
                    Description = "Razer BlackShark V2 Pro 2023 - Tai nghe Esports không dây hàng đầu. Kết nối HyperSpeed Wireless, màng loa TriForce Titanium 50mm, micro định hướng siêu rõ nét và thời lượng pin khủng lên đến 70 giờ.", 
                    CategoryId = 3,
                    ImageUrl = "https://picsum.photos/id/4/600/400",
                    ImageUrls = new List<string> { "https://picsum.photos/id/3/600/400", "https://picsum.photos/id/2/600/400" }
                }
            };
        }
        
        public IEnumerable<Product> GetAll()
        {
            return _products;
        }
        
        public Product GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
        
        public void Add(Product product)
        {
            product.Id = _products.Max(p => p.Id) + 1;
            _products.Add(product);
        }
        
        public void Update(Product product)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index != -1)
            {
                _products[index] = product;
            }
        }
        
        public void Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }
    }
}
