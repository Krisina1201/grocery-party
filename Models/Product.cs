using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace HappyCucucmber.Modelss;

public partial class Product
{
    public string ProductArticleNumber { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string ProductDescription { get; set; } = null!;

    public string ProductCategory { get; set; } = null!;

    public string ProductPhoto { get; set; } = null!;

    public string ProductManufacturer { get; set; } = null!;

    public decimal ProductCost { get; set; }

    public short? ProductDiscountAmount { get; set; }

    public int ProductQuantityInStock { get; set; }

    public string? ProductStatus { get; set; }

    public int? ProductSale { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public Bitmap? ImagePath
    {
        get
        {
            try
            {
                if (string.IsNullOrEmpty(ProductPhoto)) return null;

                var fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ProductPhoto);
                if (System.IO.File.Exists(fullPath))
                {
                    return new Bitmap(fullPath);
                }
            }
            catch
            {
            }
            return null;
        }
    }

    public decimal FinalCost
    {
        get
        {
            if (ProductSale.HasValue && ProductSale.Value > 0)
            {
                return ProductCost - (ProductCost * ProductSale.Value / 100);
            }
            return ProductCost;
        }
    }
}
