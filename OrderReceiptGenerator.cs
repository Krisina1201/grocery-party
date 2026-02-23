using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using HappyCucucmber.Modelss;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HappyCucucmber
{
    public class OrderReceiptGenerator
    {
        private readonly Order _order;
        private readonly List<Product> _products;
        private readonly User _user;
        private readonly string _pickupCode;
        private readonly int _deliveryDays;

        public OrderReceiptGenerator(Order order, List<Product> products, User user = null)
        {
            _order = order;
            _products = products;
            _user = user;
            
            Random random = new Random();
            _pickupCode = random.Next(100, 999).ToString();

            _deliveryDays = DetermineDeliveryDays();
        }

        private int DetermineDeliveryDays()
        {
            bool allInStock = _products.All(p => p.ProductQuantityInStock > 3);

            return allInStock ? 3 : 6;
        }

        public byte[] GeneratePdf()
        {
            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Row(row =>
                        {
                            row.RelativeItem().Column(column =>
                            {
                                column.Item().Text("ТАЛОН ЗАКАЗА")
                                    .FontSize(20).Bold().FontColor(Colors.Blue.Medium);
                                column.Item().Text($"Номер заказа: {_order.OrderId}")
                                    .FontSize(14);
                                column.Item().Text($"Дата заказа: {_order.OrderDeliveryDate:dd.MM.yyyy HH:mm}")
                                    .FontSize(12);
                            });
                        });

                    page.Content()
                        .PaddingVertical(10)
                        .Column(column =>
                        {
                            if (_user != null)
                            {
                                column.Item().PaddingBottom(10)
                                    .Text($"Клиент: {_user.UserSurname} {_user.UserName} {_user.UserPatronymic}")
                                    .FontSize(12).FontColor(Colors.Green.Medium);
                            }

                            column.Item().Text("Состав заказа:")
                                .FontSize(14).Bold();

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(120);
                                    columns.RelativeColumn();
                                    columns.ConstantColumn(80);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Text("Товар").Bold();
                                    header.Cell().Text("Цена со скидкой").Bold();
                                    header.Cell().Text("Скидка").Bold();
                                });

                                decimal totalSum = 0;
                                decimal totalDiscount = 0;

                                foreach (var product in _products)
                                {
                                    table.Cell().Text(product.ProductName);
                                    table.Cell().Text($"{product.FinalCost:C}");
                                    table.Cell().Text($"{product.ProductSale ?? 0}%");

                                    totalSum += product.FinalCost;
                                    totalDiscount += (product.ProductCost - product.FinalCost);
                                }
                            });

                            column.Item().PaddingTop(10)
                                .AlignRight()
                                .Column(totalColumn =>
                                {
                                    //totalColumn.Item().Text($"Сумма скидки: {_order.totalDiscount:C}")
                                    //    .FontSize(12);
                                    //totalColumn.Item().Text($"ИТОГО: {totalSum:C}")
                                    //    .FontSize(14).Bold(); 
                                    totalColumn.Item().Text($"Сумма скидки: {14:C}")
                                        .FontSize(12);
                                    totalColumn.Item().Text($"ИТОГО: {14:C}")
                                        .FontSize(14).Bold();
                                });

                            column.Item().PaddingTop(10)
                                .Text($"Пункт выдачи: {_order.OrderPickupPoint}")
                                .FontSize(12);

                            column.Item().PaddingTop(5)
                                .Text($"Срок доставки: {_deliveryDays} дней")
                                .FontSize(12);

                            column.Item().PaddingTop(15)
                                .PaddingBottom(10)
                                .AlignCenter()
                                .Text($"Код получения: {_pickupCode}")
                                .FontSize(24).Bold().FontColor(Colors.Red.Medium);

                            column.Item().PaddingTop(10)
                                .Text("Для получения заказа необходимо назвать код получения")
                                .FontSize(10).Italic().FontColor(Colors.Grey.Medium);
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Спасибо за покупку!").FontSize(10);
                            text.Span($"  |  Сгенерировано: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(8);
                        });
                });
            });

            using (var stream = new MemoryStream())
            {
                document.GeneratePdf(stream);
                return stream.ToArray();
            }
        }

        public string GenerateReceiptText()
        {
            var sb = new StringBuilder();
            sb.AppendLine("ТАЛОН ЗАКАЗА");
            sb.AppendLine($"Номер заказа: {_order.OrderId}");
            sb.AppendLine($"Дата заказа: {_order.OrderDeliveryDate:dd.MM.yyyy HH:mm}");

            if (_user != null)
            {
                sb.AppendLine($"Клиент: {_user.UserSurname} {_user.UserName} {_user.UserPatronymic}");
            }

            sb.AppendLine("\nСостав заказа:");

            decimal totalSum = 0;
            decimal totalDiscount = 0;

            foreach (var product in _products)
            {
                sb.AppendLine($"- {product.ProductName}: {product.FinalCost:C} (скидка: {product.ProductSale ?? 0}%)");
                totalSum += product.FinalCost;
                totalDiscount += (product.ProductCost - product.FinalCost);
            }

            sb.AppendLine($"\nСумма скидки: {totalDiscount:C}");
            sb.AppendLine($"ИТОГО: {totalSum:C}");
            sb.AppendLine($"\nПункт выдачи: {_order.OrderPickupPoint}");
            sb.AppendLine($"Срок доставки: {_deliveryDays} дней");
            sb.AppendLine($"\nКОД ПОЛУЧЕНИЯ: {_pickupCode}");

            return sb.ToString();
        }
    }
}