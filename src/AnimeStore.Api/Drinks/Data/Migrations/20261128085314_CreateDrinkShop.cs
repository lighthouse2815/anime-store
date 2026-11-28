using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnimeStore.Api.Drinks.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateDrinkShop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "drink_shop");

            migrationBuilder.CreateTable(
                name: "Category",
                schema: "drink_shop",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Icon = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Image = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ShowOnHome = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Revision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StoreCities",
                schema: "drink_shop",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Revision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreCities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Drinks",
                schema: "drink_shop",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Image = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(12,0)", precision: 12, scale: 0, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Revision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Drinks_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "drink_shop",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Stores",
                schema: "drink_shop",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Phone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Hours = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Address = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CityId = table.Column<Guid>(type: "uuid", nullable: true),
                    Photo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    NavigationUrl = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    AcceptsOrders = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Revision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stores_StoreCities_CityId",
                        column: x => x.CityId,
                        principalSchema: "drink_shop",
                        principalTable: "StoreCities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                schema: "drink_shop",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: true),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: true),
                    StoreName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    StoreAddress = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    CustomerName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CustomerPhone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    DeliveryAddress = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Fulfillment = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Stores_StoreId",
                        column: x => x.StoreId,
                        principalSchema: "drink_shop",
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OrderItem",
                schema: "drink_shop",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    DrinkId = table.Column<Guid>(type: "uuid", nullable: true),
                    DrinkName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(12,0)", precision: 12, scale: 0, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItem_Drinks_DrinkId",
                        column: x => x.DrinkId,
                        principalSchema: "drink_shop",
                        principalTable: "Drinks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_OrderItem_Orders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "drink_shop",
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "drink_shop",
                table: "Category",
                columns: new[] { "Id", "Icon", "Image", "Name", "Revision", "ShowOnHome", "SortOrder" },
                values: new object[,]
                {
                    { new Guid("da604c0a-66a9-0a9a-6a85-636e00000003"), "", "/images/pages/upload_image/ourtea/ourtea_657.jpg", "HƯƠNG VỊ TỪNG VÙNG", 1, false, 0 },
                    { new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "/images/pages/upload_file/ourtea/ourtea_187.svg", "/images/pages/upload_image/ourtea/ourtea_107.jpg", "TRÀ NGUYÊN VỊ", 1, true, 2 },
                    { new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "/images/pages/upload_file/ourtea/ourtea_188.svg", "/images/pages/upload_image/ourtea/ourtea_61.jpg", "TRÀ SỮA", 1, true, 4 },
                    { new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "/images/pages/upload_file/ourtea/ourtea_191.svg", "/images/pages/upload_image/ourtea/ourtea_62.jpg", "NƯỚC ÉP", 1, true, 6 },
                    { new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "/images/pages/upload_file/ourtea/ourtea_189.svg", "/images/pages/upload_image/ourtea/ourtea_575.jpg", "TRÀ LATTE", 1, true, 5 },
                    { new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "/images/pages/upload_file/ourtea/ourtea_190.svg", "/images/pages/upload_image/ourtea/ourtea_156.jpg", "MACCHIATO ĐẶC TRƯNG", 1, true, 3 },
                    { new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "/images/pages/upload_file/ourtea/ourtea_213.svg", "/images/pages/upload_image/ourtea/ourtea_221.jpg", "TRÀ KÈM TOPPING", 1, true, 1 }
                });

            migrationBuilder.InsertData(
                schema: "drink_shop",
                table: "StoreCities",
                columns: new[] { "Id", "Name", "Revision", "SortOrder" },
                values: new object[,]
                {
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "Hồ Chí Minh", 1, 8 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006c"), "Đà Nẵng", 1, 7 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "Hà Nội", 1, 6 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006e"), "Bình Dương", 1, 5 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006f"), "Hải Phòng", 1, 4 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f000000ac"), "Quảng Ninh", 1, 3 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f000000ad"), "Khánh Hòa", 1, 2 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f00000110"), "Đà Lạt", 1, 1 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f00000116"), "Huế", 1, 0 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f00002711"), "Đồng Nai", 1, 9 },
                    { new Guid("17b4123f-a3e6-f0a7-de92-f50f00002712"), "Bà Rịa - Vũng Tàu", 1, 10 }
                });

            migrationBuilder.InsertData(
                schema: "drink_shop",
                table: "Drinks",
                columns: new[] { "Id", "CategoryId", "Description", "Image", "Name", "Price", "Revision", "SortOrder" },
                values: new object[,]
                {
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000001"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000003"), "Kem phô mai mịn màng hòa cùng lục trà tươi và mứt quả mọng chua ngọt, tạo nên sự cân bằng tinh tế giữa vị béo mặn và ngọt dịu.", "/images/pages/upload_image/ourtea/ourtea_218.jpg", "Lục trà sữa kem phô mai dâu", 35000m, 1, 0 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000002"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000003"), "Đường thốt nốt Gula Melaka kết hợp với trà sữa đặc trưng của KOI, mang đến từng ngụm ngọt ngào đầy hấp dẫn.", "/images/pages/upload_image/ourtea/ourtea_628.jpg", "Trà sữa đường thốt nốt", 39000m, 1, 1 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000003"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000003"), "Matcha Uji tuyển chọn cùng những lớp sắc xanh và trắng cuốn hút gợi lời mời đến một buổi thưởng trà thanh nhã.", "/images/pages/upload_image/ourtea/ourtea_219.jpg", "Uji Matcha Latte", 42000m, 1, 2 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000004"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000003"), "Trà sữa Thái đặc trưng của KOI kết hợp cùng topping giòn đặc biệt, mang đến trải nghiệm thú vị cho vị giác.", "/images/pages/upload_image/ourtea/ourtea_656.jpg", "Trà Thái topping giòn", 45000m, 1, 3 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000005"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000003"), "Vị lý chua đen chua ngọt hòa cùng hồng trà đậm đà, gợi lại niềm vui tuổi thơ.", "/images/pages/upload_image/ourtea/ourtea_623.jpg", "Hồng trà Ribena", 49000m, 1, 4 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000006"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000003"), "Sữa đặc kết hợp với trà sữa ô long đặc trưng của KOI, tạo nên vị béo ngậy và mượt mà.", "/images/pages/upload_image/ourtea/ourtea_629.jpg", "Trà sữa ô long sữa đặc", 55000m, 1, 5 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000007"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "Hồng trà Assam cổ điển kết hợp bột kem béo mịn và trân châu hoàng kim dai mềm, tạo nên trà sữa KOI đặc trưng.", "/images/pages/upload_image/ourtea/ourtea_221.jpg", "Trà sữa trân châu hoàng kim", 59000m, 1, 0 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000008"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "Kem vani béo mịn hòa cùng hồng trà đậm vị, trở thành món giải nhiệt tuyệt vời cho mùa hè.", "/images/pages/upload_image/ourtea/ourtea_223.jpg", "Hồng trà kem", 35000m, 1, 1 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000009"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "Sương sáo mềm mượt kết hợp cùng lục trà sữa dịu nhẹ, mang đến bất ngờ ngọt ngào như một món tráng miệng.", "/images/pages/upload_image/ourtea/ourtea_225.jpg", "Lục trà sữa sương sáo", 39000m, 1, 2 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000000a"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "Taro Q thơm dẻo hòa quyện cùng trà sữa tươi, mang đến cảm giác ngon miệng trong từng lần thưởng thức.", "/images/pages/upload_image/ourtea/ourtea_227.jpg", "Hồng trà latte Taro Q", 42000m, 1, 3 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000000b"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "Lục trà chanh dây kết hợp những miếng nha đam mọng nước, mang đến một mùa hè vui tươi, mát lành trong ly trà.", "", "Lục trà chanh dây nha đam", 45000m, 1, 4 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000000c"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "Thạch konjac dai mềm kết hợp với trà sữa ô long, mang đến cảm giác thỏa thích và trọn vị.", "", "Trà sữa ô long thạch konjac", 49000m, 1, 5 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000000d"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "Vừa nhâm nhi thạch dừa dai ngon, vừa thưởng thức lục trà sữa đặc trưng: đậm vị mà vẫn mát lành.", "", "Lục trà sữa thạch dừa", 55000m, 1, 6 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000000e"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002d"), "Vị đường đen của thạch konjac làm nổi bật nét béo mịn của trà sữa, tạo nên món ngon ngọt ngào, hấp dẫn.", "", "Trà sữa thạch konjac đường đen", 59000m, 1, 7 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000000f"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "Lục trà hòa cùng hương lài nhẹ nhàng, giúp cơ thể và tâm trí thư thái.", "/images/pages/upload_image/ourtea/ourtea_228.jpg", "Lục trà lài", 35000m, 1, 0 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000010"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "Hồng trà Assam đậm đà mà êm dịu, thoảng hương mạch nha và không đắng gắt.", "/images/pages/upload_image/ourtea/ourtea_230.jpg", "Hồng trà Assam", 39000m, 1, 1 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000011"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "Ô long có hương thơm gợi caramel và hậu vị sâu, mang cảm giác trong lành như thưởng thức dòng nước suối trên núi.", "/images/pages/upload_image/ourtea/ourtea_232.jpg", "Trà ô long hoàng kim", 42000m, 1, 2 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000012"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "Mật ong ngọt dịu hòa với lục trà thanh mát theo tỷ lệ cân bằng, cho từng ngụm đậm hương mà dễ uống.", "/images/pages/upload_image/ourtea/ourtea_233.jpg", "Lục trà mật ong", 45000m, 1, 3 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000013"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "Hương vải nồng nàn kết hợp hồng trà êm dịu, để hương trái cây và hương trà đan xen như đang dạo giữa vườn vải.", "/images/pages/upload_image/ourtea/ourtea_234.jpg", "Hồng trà vải", 49000m, 1, 4 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000014"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "Chanh tươi chua dịu kết hợp lục trà thanh mát, là lựa chọn giải khát lý tưởng.", "/images/pages/upload_image/ourtea/ourtea_235.jpg", "Lục trà chanh tươi", 55000m, 1, 5 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000015"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "Mỗi ngụm lục trà thơm là bất ngờ thú vị từ vị chua ngọt của tắc và xí muội.", "", "Lục trà số 8", 59000m, 1, 6 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000016"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000004"), "Chanh dây tươi tắn kết hợp cùng lục trà thơm dịu, đánh thức hương vị nhiệt đới.", "", "Lục trà chanh dây", 35000m, 1, 7 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000017"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "Hồng trà đậm vị hòa cùng lớp kem sữa mịn được pha chế riêng, tạo nên trải nghiệm mượt mà, trọn vẹn.", "/images/pages/upload_image/ourtea/ourtea_237.jpg", "Hồng trà Macchiato", 39000m, 1, 0 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000018"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "Lớp kem sữa mịn kết hợp với hương ô long rang thanh nhã, mang đến trải nghiệm trà riêng biệt và tinh tế.", "/images/pages/upload_image/ourtea/ourtea_239.jpg", "Ô long Macchiato", 42000m, 1, 1 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000019"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "Caramel thơm ngọt hòa quyện trong hồng trà đậm vị, phủ bên trên lớp kem sữa mềm mịn.", "/images/pages/upload_image/ourtea/ourtea_240.jpg", "Hồng trà caramel Macchiato", 45000m, 1, 2 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000001a"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "Hương vải hòa cùng hồng trà đậm đà; lớp kem sữa làm hậu vị thêm mượt mà và nhiều tầng hương.", "/images/pages/upload_image/ourtea/ourtea_241.jpg", "Hồng trà vải Macchiato", 49000m, 1, 3 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000001b"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "Đào ngọt kết hợp lục trà thanh dịu và kem sữa, tạo nên thức uống nhẹ nhàng mà tròn vị.", "/images/pages/upload_image/ourtea/ourtea_243.jpg", "Lục trà đào Macchiato", 55000m, 1, 4 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000001c"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "Chanh dây nhiệt đới kết hợp lục trà thơm và kem sữa mịn, nhân đôi vị chua dịu, mát lành.", "", "Lục trà chanh dây Macchiato", 59000m, 1, 5 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000001d"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "Xoài kết hợp ô long thanh nhã và lớp kem sữa mịn, mang đến cảm nhận hài hòa, tinh tế.", "", "Ô long xoài Macchiato", 35000m, 1, 6 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000001e"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002c"), "Nhân đôi vị ngọt và niềm vui với Ovaltine quen thuộc cùng lớp kem Macchiato đặc trưng.", "", "Ovaltine Macchiato", 39000m, 1, 7 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000001f"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "Thanh mát mà béo mịn, lục trà sữa có hương vị nhẹ nhàng, hài hòa khiến bạn muốn thưởng thức thêm.", "/images/pages/upload_image/ourtea/ourtea_567.jpg", "Lục trà sữa", 42000m, 1, 0 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000020"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "Ô long rang hòa cùng vị sữa béo mịn. Mỗi ngụm đều mở ra những tầng hương vị và niềm vui.", "/images/pages/upload_image/ourtea/ourtea_570.jpg", "Trà sữa ô long", 45000m, 1, 1 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000021"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "Hạt phỉ thơm hòa với trà sữa béo mịn, gợi cảm giác ấm áp, dễ chịu của mùa thu.", "/images/pages/upload_image/ourtea/ourtea_572.jpg", "Trà sữa hạt phỉ", 49000m, 1, 2 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000022"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "Vị ngọt caramel trong trà sữa đậm đà tạo nên sức hút khó cưỡng.", "/images/pages/upload_image/ourtea/ourtea_573.jpg", "Trà sữa caramel", 55000m, 1, 3 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000023"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "Mật ong ngọt dịu gặp trà sữa béo mịn, nhẹ nhàng như tia nắng trong ngày ấm áp.", "/images/pages/upload_image/ourtea/ourtea_574.jpg", "Trà sữa mật ong", 59000m, 1, 4 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000024"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "Mạch nha hòa cùng sữa béo mịn, tạo nên hương vị hấp dẫn không thể bỏ lỡ.", "", "Ovaltine", 35000m, 1, 5 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000025"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "Món ngon dành cho người yêu chocolate, mang đến vị chocolate béo mịn, đậm đà trong từng ngụm.", "", "Sữa chocolate", 39000m, 1, 6 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000026"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000005"), "Cacao đậm vị hòa quyện cùng sữa béo mịn theo cách hài hòa như một điệu múa trong từng ngụm.", "", "Cacao Barry", 42000m, 1, 7 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000027"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "Hồng trà đậm đà, êm dịu kết hợp sữa tươi, tạo nên vị cân bằng và trọn vẹn.", "/images/pages/upload_image/ourtea/ourtea_575.jpg", "Hồng trà latte", 45000m, 1, 0 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000028"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "Lục trà thanh mát và sữa tươi ngọt dịu mang cảm giác nhẹ nhàng như gió xuân.", "/images/pages/upload_image/ourtea/ourtea_577.jpg", "Lục trà latte", 49000m, 1, 1 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000029"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "Ô long rang tinh tế kết hợp sữa tươi ngọt dịu, tạo nên nhiều tầng hương vị thanh nhã.", "/images/pages/upload_image/ourtea/ourtea_579.jpg", "Ô long latte", 55000m, 1, 2 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000002a"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "Matcha hơi đắng hòa quyện cùng sữa tươi, mang đến khoảnh khắc thưởng trà tao nhã.", "/images/pages/upload_image/ourtea/ourtea_652.jpg", "Matcha latte", 59000m, 1, 3 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000002b"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "Hương hạt phỉ và trà sữa thơm tạo nên hương vị riêng biệt, ấm áp.", "", "Hồng trà latte hạt phỉ", 35000m, 1, 4 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000002c"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "Caramel ngọt, hồng trà đậm và sữa mịn hòa thành bản phối hương vị hài hòa.", "", "Hồng trà latte caramel", 39000m, 1, 5 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000002d"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "Cacao đậm cùng sữa tươi ngọt dịu mang đến hương vị thanh lịch, tinh tế.", "", "Cacao Barry latte", 42000m, 1, 6 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000002e"), new Guid("da604c0a-66a9-0a9a-6a85-636e0000002b"), "Đường đen kiểu Okinawa với hương khói nhẹ kết hợp trà sữa mượt mà, tạo nên vị ngon cuốn hút.", "", "Hồng trà latte đường đen", 45000m, 1, 7 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb0000002f"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "Hương mật ong thơm dịu mời bạn tận hưởng phút giây mát lành và thư thái.", "/images/pages/upload_image/ourtea/ourtea_583.jpg", "Mật ong đá", 49000m, 1, 0 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000030"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "Nước chanh vắt tươi chua dịu, giúp giải khát và làm mát cơ thể.", "/images/pages/upload_image/ourtea/ourtea_584.jpg", "Nước chanh tươi", 55000m, 1, 1 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000031"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "Nước tắc vắt tươi chua ngọt là bạn đồng hành lý tưởng cho mùa hè.", "/images/pages/upload_image/ourtea/ourtea_585.jpg", "Nước tắc tươi", 59000m, 1, 2 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000032"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "Tắc kết hợp xí muội, tạo nên thức uống mùa hè chua dịu và có vị mặn nhẹ thú vị.", "/images/pages/upload_image/ourtea/ourtea_586.jpg", "Nước ép số 8", 35000m, 1, 3 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000033"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "Nước trái cây tươi cùng mật ong ngọt dịu, lựa chọn giải khát lý tưởng trong ngày nóng.", "/images/pages/upload_image/ourtea/ourtea_587.jpg", "Chanh tắc mật ong", 39000m, 1, 4 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000034"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "Xí muội kết hợp chanh tươi, chua ngọt như hương vị của tình yêu.", "/images/pages/upload_image/ourtea/ourtea_588.jpg", "Chanh xí muội", 42000m, 1, 5 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000035"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "Chanh thanh nhẹ kết hợp Yakult, tiếp thêm sức sống cho cả ngày.", "/images/pages/upload_image/ourtea/ourtea_589.jpg", "Chanh Yakult", 45000m, 1, 6 },
                    { new Guid("0c96179d-f583-4759-b90e-e5cb00000036"), new Guid("da604c0a-66a9-0a9a-6a85-636e00000006"), "Xoài thơm kết hợp Yakult tạo nên vị nhiệt đới đầy tươi mát.", "", "Xoài Yakult", 49000m, 1, 7 }
                });

            migrationBuilder.InsertData(
                schema: "drink_shop",
                table: "Stores",
                columns: new[] { "Id", "AcceptsOrders", "Address", "CityId", "Hours", "Name", "NavigationUrl", "Phone", "Photo", "Revision", "SortOrder" },
                values: new object[,]
                {
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000001a"), true, "Số 38 đường Phan Trung, khu phố 28, phường Tam Hiệp, thành phố Đồng Nai, Việt Nam", new Guid("17b4123f-a3e6-f0a7-de92-f50f00002711"), "09:00-22:00", "Phan Trung", "", "(+84) 25-1730-8199", "", 1, 26 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000001b"), true, "Số 05 đường Trung Hòa, phường Yên Hòa, thành phố Hà Nội, Việt Nam", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "08:00-22:00", "Trung Hòa", "", "(+84) 24-7302-8399", "", 1, 27 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000001c"), true, "Số 31 đường Bà Triệu, phường Cửa Nam, thành phố Hà Nội, Việt Nam", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "08:00-22:00", "Bà Triệu", "", "(+84) 24-7303-8299", "", 1, 28 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000001d"), true, "Lô T133, tầng 1, AEON Mall Huế, số 08 đường Võ Nguyên Giáp, phường An Đông, thành phố Huế, Việt Nam", new Guid("17b4123f-a3e6-f0a7-de92-f50f00000116"), "10:00-22:00 (Mon-Fri) 09:00-22:00 (Sat-Sun)", "AEON Mall Huế", "", "(+84) 23-4370-0688", "", 1, 29 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000001e"), true, "86 đường Lê Lợi, phường Thuận Hóa, thành phố Huế, Việt Nam", new Guid("17b4123f-a3e6-f0a7-de92-f50f00000116"), "8:00-22:00", "Lê Lợi", "", "(+84) 23-4730-1988", "", 1, 30 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000001f"), true, "151–151A đường Nguyễn Văn Thoại, phường An Hải, thành phố Đà Nẵng, Việt Nam", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006c"), "09:00 - 22:00", "Nguyễn Văn Thoại", "", "(+84) 23-6730-8288", "", 1, 31 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000001cc"), true, "400 đường Tân Sơn Nhì, phường Tân Sơn Nhì, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Tân Sơn Nhì", "", "(+84) 28-7123-3388", "", 1, 460 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000001cd"), true, "30 đường Trần Phú, phường Xuân Hương, thành phố Đà Lạt, tỉnh Lâm Đồng", new Guid("17b4123f-a3e6-f0a7-de92-f50f00000110"), "08:00-22:00", "Trần Phú", "", "(+84) 26-3730-1988", "", 1, 461 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000001ce"), true, "Tầng trệt, tòa nhà Republic Plaza, 18E đường Cộng Hòa, phường Tân Sơn Nhất, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Republic Plaza", "", "(+84) 28-7305-8388", "", 1, 462 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000001cf"), true, "Gian B1-31B, tầng hầm B1, trung tâm thương mại Hanoi Centre, 175 đường Nguyễn Thái Học, phường Ô Chợ Dừa, Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "09:30-21:30 (Mon-Thu) / 09:30-20:00 (Fri-Sun)", "Hanoi Centre", "", "(+84) 24-7305-9688", "", 1, 463 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000001d0"), true, "Đường số 1, khu dân cư Riviera Point, phường Tân Mỹ, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00 (Mon-Fri) / 09:00-22:00 (Sat-Sun)", "Riviera Point", "", "(+84) 28-7890-9688", "", 1, 464 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000347"), true, "136 Hồ Tùng Mậu, phường Bắc Từ Liêm, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "", "Rox Center Goldmark City", "", "(+84) 24-7306-8568", "", 1, 839 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000348"), true, "26 Nguyễn Đức Cảnh, phường Lê Chân, thành phố Hải Phòng", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006f"), "", "Nguyễn Đức Cảnh", "", "(+84) 22-5730-7899", "", 1, 840 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000349"), true, "544 Nguyễn Văn Cừ, phường Bồ Đề, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "", "Nguyễn Văn Cừ", "", "(+84) 24-7303-5568", "", 1, 841 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000034a"), true, "13-14 B7 Phạm Ngọc Thạch, phường Kim Liên, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "", "Phạm Ngọc Thạch", "", "(+84) 24-7306-9268", "", 1, 842 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000034b"), true, "34 Hoàng Quốc Việt, phường Nghĩa Đô, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "", "Hoàng Quốc Việt", "", "(+84) 24-7303-0688", "", 1, 843 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000034c"), true, "249A1-249A2 Nguyễn Văn Luông, phường Bình Phú, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "", "Nguyễn Văn Luông", "", "(+84) 28-7101-1988", "", 1, 844 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000356"), true, "Số 15 Lê Thánh Tôn, phường Lộc Thọ, thành phố Nha Trang, tỉnh Khánh Hòa", new Guid("17b4123f-a3e6-f0a7-de92-f50f000000ad"), "8:00-22:00", "Lê Thánh Tôn", "", "(+84) 25-8730-3199", "", 1, 854 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000357"), true, "Lô CP.B1.K05, Capital Place, số 29 đường Liễu Giai, phường Ngọc Khánh, quận Ba Đình, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "7:30-18:00 (Mon-Fri) / Closed (Sat-Sun)", "Capital Place", "", "(+84) 24-7309-1966", "", 1, 855 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000358"), true, "Gian B10, tầng 1, trung tâm thương mại Syrena, số 51 Xuân Diệu, phường Tây Hồ, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "9:00-21:00", "Syrena TOGO", "", "(+84) 24-7302-6599", "", 1, 856 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000359"), true, "Số 23 LK6C-12, làng Việt kiều châu Âu, khu đô thị mới Mỗ Lao, đường Nguyễn Văn Lộc, phường Mỗ Lao, quận Hà Đông, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "9:00-18:00", "Nguyễn Văn Lộc", "", "(+84) 24-7306-1688", "", 1, 857 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000035a"), true, "Nhà phố số SH4-7, đường 25 Tháng 4, phường Bạch Đằng, thành phố Hạ Long, tỉnh Quảng Ninh", new Guid("17b4123f-a3e6-f0a7-de92-f50f000000ac"), "8:00-22:00", "Times Garden", "", "(+84) 20-3730-7988", "", 1, 858 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000035b"), true, "Số 168 Nguyễn Gia Trí, phường Thạnh Mỹ Tây, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "9:00-22:00", "Nguyễn Gia Trí", "", "(+84) 28-7123-3899", "", 1, 859 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000035c"), true, "Số 2.0.06, tầng trệt và tầng 1, khối đế P2, khu A6 (Alnata Plus – Celadon City), số 02 đường Tân Thành, phường Tân Sơn Nhì, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "9:00-22:00", "Celadon Boulevard", "", "(+84) 28-7307-0988", "", 1, 860 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000035d"), true, "Số 16 đường Quốc Hương, phường Thảo Điền, thành phố Thủ Đức, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "9:00-22:00", "Xuân Thủy", "", "(+84) 28-7307-3688", "", 1, 861 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000035e"), true, "Số 837A đường Tạ Quang Bửu, phường Chánh Hưng, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "9:00-22:00", "Tạ Quang Bửu", "", "(+84) 28-7306-3099", "", 1, 862 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000003ee"), true, "Số 119 Trần Duy Hưng, phường Trung Hòa, quận Cầu Giấy, Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "10:00-22:00", "Trần Duy Hưng", "", "(+84) 24-7108-9088", "/images/pages/upload_image/store/store_528.png", 1, 1006 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000003f1"), true, "19 Trưng Nhị, phường 1, thành phố Vũng Tàu", new Guid("17b4123f-a3e6-f0a7-de92-f50f00002712"), "10:00-23:00", "Trưng Nhị", "", "(+84) 254-7303-588", "/images/pages/upload_image/store/store_560.png", 1, 1009 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000003f3"), true, "Số 377 đường Cầu Giấy, tổ 11, phường Dịch Vọng, quận Cầu Giấy, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "09:00-22:00", "Cầu Giấy TOGO", "", "(+84) 24-7109-3588", "/images/pages/upload_image/store/store_559.jpg", 1, 1011 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000003f7"), true, "790 Sư Vạn Hạnh, phường 12, quận 10, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Sư Vạn Hạnh", "", "(+84) 28-7107-6588", "/images/pages/upload_image/store/store_558.png", 1, 1015 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000402"), true, "12 Nguyễn Sơn, phường Phú Thọ Hòa, quận Tân Phú, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Nguyễn Sơn", "", "(+84) 28-7100-7688", "/images/pages/upload_image/store/store_554.png", 1, 1026 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000408"), true, "469 Trần Hưng Đạo, An Hải Tây, Sơn Trà, thành phố Đà Nẵng", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006c"), "09:00-22:00", "Trần Hưng Đạo", "", "(+84) 23-6730-9188", "/images/pages/upload_image/store/store_530.png", 1, 1032 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000409"), true, "Số 1.19, tầng 1, tòa S2.05, khu A – dự án công viên và khu dân cư Phước Thiện, số 512 đường Nguyễn Xiển, khu phố Long Hòa, phường Long Thạnh Mỹ, thành phố Thủ Đức, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Grand Park", "", "(+84) 28-7105-7688", "", 1, 1033 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000040e"), true, "Phòng 02, tầng 1, tòa nhà Hoàng Thành, 114 Mai Hắc Đế, phường Lê Đại Hành, quận Hai Bà Trưng, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "09:00-22:00", "Hoàng Thành Tower", "", "(+84) 24-7109-7688", "", 1, 1038 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000412"), true, "Số 1-65, tầng 1, trung tâm thương mại Lotte Mall Hà Nội, số 272 đường Võ Chí Công, phường Phú Thượng, quận Tây Hồ, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "09:00-22:00", "Lotte Mall Hà Nội", "", "(+84) 24-7102-7688", "/images/pages/upload_image/store/store_527.png", 1, 1042 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000417"), true, "Cửa hàng 16, lô M8, khu Phú Mỹ Hưng – Midtown, phường Tân Phú, quận 7, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00", "Midtown Phú Mỹ Hưng", "", "(+84) 28-7101-8988", "/images/pages/upload_image/store/store_552.png", 1, 1047 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000425"), true, "176B Hậu Giang, phường 6, quận 6, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Hậu Giang", "", "(+84) 28-7308-8588", "/images/pages/upload_image/store/store_549.png", 1, 1061 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000042a"), true, "Lô T149, tầng 1, trung tâm thương mại AEON Mall Long Biên, số 27 đường Cổ Linh, phường Long Biên, quận Long Biên, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "10:00-22:00 (Mon-Fri) / 09:00-22:00 (Sat-Sun)", "AEON Long Biên", "", "(+84) 24-7302-5988", "/images/pages/upload_image/store/store_525.png", 1, 1066 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000042f"), true, "29 Thảo Điền, phường Thảo Điền, quận 2, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00", "Thảo Điền", "", "(+84) 28-7308-3988", "/images/pages/upload_image/store/store_548.png", 1, 1071 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000436"), true, "Lô T101, tầng 1, trung tâm thương mại AEON Mall Hải Phòng Lê Chân, số 10 Võ Nguyên Giáp, phường Kênh Dương, quận Lê Chân, thành phố Hải Phòng", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006f"), "09:00-22:00", "AEON Lê Chân", "", "(+84) 22-5730-8988", "/images/pages/upload_image/store/store_520.png", 1, 1078 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000043d"), true, "Lô G46, tầng trệt, AEON Mall Bình Dương Canary, số 01 đại lộ Bình Dương, khu phố Bình Giao, phường Thuận Giao, thành phố Thuận An, tỉnh Bình Dương", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006e"), "10:00-22:00 (Mon-Fri) / 09:00-22:00 (Sat-Sun)", "AEON Bình Dương", "", "(+84) 27-4730-0688", "/images/pages/upload_image/store/store_522.png", 1, 1085 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000440"), true, "TN-K3-K4, trung tâm thương mại Vincom, tòa nhà Vincom Mega Mall Times City", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "10:00-22:00 (Mon-Fri) / 09:30-22:00 (Sat-Sun)", "Vincom Times City", "", "(+84) 24-7302-0188", "", 1, 1088 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000447"), true, "Căn SH 7 – Biconsi Tower, đường số 01, trung tâm thương mại Bình Dương Square, phường Phú Lợi, thành phố Thủ Dầu Một, tỉnh Bình Dương", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006e"), "10:00-22:00", "Bình Dương Square", "", "(+84) 27-4730-5188", "/images/pages/upload_image/store/store_521.png", 1, 1095 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000449"), true, "L1-16, trung tâm thương mại Vincom Center Phạm Ngọc Thạch, Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "10:00-22:00 (Mon-Fri) / 09:30-22:00 (Sat-Sun)", "Vincom Phạm Ngọc Thạch", "", "(+84) 24-7301-7588", "/images/pages/upload_image/store/store_523.png", 1, 1097 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000044c"), true, "B1-R3-K4B, tòa nhà Vincom Mega Mall Royal City, số 72A đường Nguyễn Trãi, phường Thượng Đình, quận Thanh Xuân, Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "10:00-22:00 (Mon-Fri) / 09:30-22:00 (Sat-Sun)", "Vincom Royal City", "", "(+84) 24-7301-9588", "", 1, 1100 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000044f"), true, "172-174 Bàu Cát, phường 14, quận Tân Bình, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Bàu Cát", "", "(+84) 28-3065-188", "/images/pages/upload_image/store/store_547.png", 1, 1103 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000454"), true, "T145-1, trung tâm AEON Mall Hà Đông, tổ dân phố Hoàng Văn Thụ, phường Dương Nội, quận Hà Đông, thành phố Hà Nội", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006d"), "10:00-22:00 (Mon-Fri) / 09:00-22:00 (Sat-Sun)", "AEON Mall Hà Đông", "", "(+84) 24-7307-5188", "", 1, 1108 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000457"), true, "GF-54, Crescent Mall giai đoạn 2, đường Tôn Dật Tiên, phường Tân Phú, quận 7, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00", "Crescent Mall", "", "(+84) 28-7302-5288", "/images/pages/upload_image/store/store_546.png", 1, 1111 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000045d"), true, "87 Nguyễn Văn Linh, Nam Dương, quận Hải Châu, thành phố Đà Nẵng", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006c"), "09:00-22:00", "Nguyễn Văn Linh", "", "(+84) 23-6730-1988", "/images/pages/upload_image/store/store_529.png", 1, 1117 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000045f"), true, "Tầng 1, F70, AEON Mall Tân Phú, 30 Bờ Bao Tân Thắng, phường Sơn Kỳ, quận Tân Phú, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00 (Mon-Fri) / 09:00-22:00 (Sat-Sun)", "AEON Mall Tân Phú", "", "(+84) 28-7300-9788", "/images/pages/upload_image/store/store_545.png", 1, 1119 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000463"), true, "B3-08-09, số 72 Lê Thánh Tôn và 45A Lý Tự Trọng, phường Bến Nghé, quận 1, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00 (Mon-Fri) / 09:30-22:00 (Sat-Sun)", "Vincom Đồng Khởi", "", "(+84) 28-7300-1588", "/images/pages/upload_image/store/store_544.png", 1, 1123 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000467"), true, "266 Nguyễn Tri Phương, phường 04, quận 10, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Nguyễn Tri Phương", "", "(+84) 28-7300-3088", "/images/pages/upload_image/store/store_543.png", 1, 1127 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000046b"), true, "88 Song Hành, phường An Phú, quận 2, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:30-22:00", "Estella", "", "(+84) 28-7307-9688", "/images/pages/upload_image/store/store_541.png", 1, 1131 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000046f"), true, "372 Võ Văn Ngân, phường Bình Thọ, quận Thủ Đức, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Võ Văn Ngân", "", "(+84) 28-7306 9688", "/images/pages/upload_image/store/store_540.png", 1, 1135 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000473"), true, "L6.2 khu dân cư City Land, đường Phan Văn Trị, phường 5, quận Gò Vấp, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Gò Vấp", "", "(+84) 28-7301-6588", "/images/pages/upload_image/store/store_539.png", 1, 1139 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000477"), true, "137 Cù Lao, phường 2, quận Phú Nhuận, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Pasteur", "", "(+84) 28-7305-1888", "", 1, 1143 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000047b"), true, "119-121 Phan Xích Long, phường 1, quận Phú Nhuận, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Phan Xích Long", "", "(+84) 28-7300-3288", "/images/pages/upload_image/store/store_538.png", 1, 1147 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000047f"), true, "235 Nguyễn Văn Cừ, phường Nguyễn Cư Trinh, quận 1, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:30-22:00", "NowZone", "", "(+84) 28-7300-4988", "/images/pages/upload_image/store/store_537.png", 1, 1151 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000483"), true, "46-48 Cao Thắng, phường 5, quận 3, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Cao Thắng", "", "(+84) 28-3818-1528", "/images/pages/upload_image/store/store_536.png", 1, 1155 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000487"), true, "157 Nguyễn Đức Cảnh, phường Tân Phong, quận 7, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00 (Mon-Fri) / 09:00-22:00 (Sat-Sun)", "Nguyễn Đức Cảnh", "", "(+84) 28-5412-5288", "", 1, 1159 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000048b"), true, "137 Cù Lao, phường 2, quận Phú Nhuận, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "11:00-19:00", "Phan Xích Long TOGO 1", "", "(+84) 28-3517-8228", "/images/pages/upload_image/store/store_534.png", 1, 1163 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000048f"), true, "Lotte 1F-31, Lotte Mart NSG, số 569 Nguyễn Hữu Thọ, phường Tân Hưng, quận 7, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00 (Mon-Fri) / 08:00-22:00 (Sat-Sun)", "Lotte Mart Quận 7", "", "(+84) 28-3771-7998", "", 1, 1167 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000493"), true, "L1-01, Pearl Plaza, số 561A Điện Biên Phủ, phường 25, quận Bình Thạnh, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Pearl Plaza", "", "(+84) 28-3899-0588", "/images/pages/upload_image/store/store_533.png", 1, 1171 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb00000496"), true, "108-110 Hồ Tùng Mậu, phường Bến Nghé, quận 1, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "09:00-22:00", "Saigon Garden", "", "(+84) 28-3821-5586", "", 1, 1174 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000049a"), true, "AEON Mall Bình Tân, số 01 đường 17A, phường Bình Trị Đông B, quận Bình Tân, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00 (Mon-Fri) / 09:00-22:00 (Sat-Sun)", "AEON Mall Bình Tân", "", "(+84) 28-3620-2098", "/images/pages/upload_image/store/store_532.png", 1, 1178 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb0000049e"), true, "161 Võ Nguyên Giáp, phường Thảo Điền, thành phố Thủ Đức, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00 (Mon-Fri) / 09:30-22:00 (Sat-Sun)", "Vincom Quận 2", "", "(+84) 28-3519-1818", "", 1, 1182 },
                    { new Guid("821b8ee6-937c-ec96-c30f-dafb000004a5"), true, "01-16, tầng 1, khu F, SC Vivo City, 1058 Nguyễn Văn Linh, khu phố 1, phường Tân Phong, quận 7, Thành phố Hồ Chí Minh", new Guid("17b4123f-a3e6-f0a7-de92-f50f0000006b"), "10:00-22:00 (Mon-Fri) / 09:00-22:00 (Sat-Sun)", "Vivo City", "", "(+84) 28-3781-9898", "/images/pages/upload_image/store/store_531.png", 1, 1189 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Drinks_CategoryId_SortOrder",
                schema: "drink_shop",
                table: "Drinks",
                columns: new[] { "CategoryId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_DrinkId",
                schema: "drink_shop",
                table: "OrderItem",
                column: "DrinkId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_OrderId",
                schema: "drink_shop",
                table: "OrderItem",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId_CreatedAt",
                schema: "drink_shop",
                table: "Orders",
                columns: new[] { "CustomerId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Status_CreatedAt",
                schema: "drink_shop",
                table: "Orders",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_StoreId",
                schema: "drink_shop",
                table: "Orders",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_CityId",
                schema: "drink_shop",
                table: "Stores",
                column: "CityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItem",
                schema: "drink_shop");

            migrationBuilder.DropTable(
                name: "Drinks",
                schema: "drink_shop");

            migrationBuilder.DropTable(
                name: "Orders",
                schema: "drink_shop");

            migrationBuilder.DropTable(
                name: "Category",
                schema: "drink_shop");

            migrationBuilder.DropTable(
                name: "Stores",
                schema: "drink_shop");

            migrationBuilder.DropTable(
                name: "StoreCities",
                schema: "drink_shop");
        }
    }
}
