using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ERP.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    IdCategory = table.Column<int>(type: "int", nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.IdCategory);
                });

            migrationBuilder.CreateTable(
                name: "CreditCard",
                columns: table => new
                {
                    IdCreditCard = table.Column<int>(type: "int", nullable: false),
                    CreditCardName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditCard", x => x.IdCreditCard);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceStatus",
                columns: table => new
                {
                    IdInvoiceStatus = table.Column<int>(type: "int", nullable: false),
                    InvoiceStatusDescription = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceStatus", x => x.IdInvoiceStatus);
                });

            migrationBuilder.CreateTable(
                name: "PaymentType",
                columns: table => new
                {
                    IdPaymentType = table.Column<int>(type: "int", nullable: false),
                    PaymentTypeDescription = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentType", x => x.IdPaymentType);
                });

            migrationBuilder.CreateTable(
                name: "Province",
                columns: table => new
                {
                    IdProvince = table.Column<int>(type: "int", nullable: false),
                    ProvinceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Province", x => x.IdProvince);
                });

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    IdRole = table.Column<int>(type: "int", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.IdRole);
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    IdSupplier = table.Column<int>(type: "int", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LegalEntityNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.IdSupplier);
                });

            migrationBuilder.CreateTable(
                name: "Tax",
                columns: table => new
                {
                    IdTax = table.Column<int>(type: "int", nullable: false),
                    TaxName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Percentage = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tax", x => x.IdTax);
                });

            migrationBuilder.CreateTable(
                name: "Warehouse",
                columns: table => new
                {
                    IdWarehouse = table.Column<int>(type: "int", nullable: false),
                    WarehouseName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouse", x => x.IdWarehouse);
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    IdCustomer = table.Column<string>(type: "nchar(15)", fixedLength: true, maxLength: 15, nullable: false),
                    IdProvince = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "date", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.IdCustomer);
                    table.ForeignKey(
                        name: "FK_Customer_Province_IdProvince",
                        column: x => x.IdProvince,
                        principalTable: "Province",
                        principalColumn: "IdProvince",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    IdRole = table.Column<int>(type: "int", nullable: false),
                    Login = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.IdUser);
                    table.ForeignKey(
                        name: "FK_User_Role_IdRole",
                        column: x => x.IdRole,
                        principalTable: "Role",
                        principalColumn: "IdRole",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    IdProduct = table.Column<int>(type: "int", nullable: false),
                    IdWarehouse = table.Column<int>(type: "int", nullable: false),
                    IdCategory = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.IdProduct);
                    table.ForeignKey(
                        name: "FK_Product_Category_IdCategory",
                        column: x => x.IdCategory,
                        principalTable: "Category",
                        principalColumn: "IdCategory",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Product_Warehouse_IdWarehouse",
                        column: x => x.IdWarehouse,
                        principalTable: "Warehouse",
                        principalColumn: "IdWarehouse",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Invoice",
                columns: table => new
                {
                    IdInvoice = table.Column<int>(type: "int", nullable: false),
                    IdCustomer = table.Column<string>(type: "nchar(15)", fixedLength: true, maxLength: 15, nullable: false),
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    IdInvoiceStatus = table.Column<int>(type: "int", nullable: false),
                    IdPaymentType = table.Column<int>(type: "int", nullable: false),
                    IdCreditCard = table.Column<int>(type: "int", nullable: true),
                    CreditCardNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoice", x => x.IdInvoice);
                    table.ForeignKey(
                        name: "FK_Invoice_CreditCard_IdCreditCard",
                        column: x => x.IdCreditCard,
                        principalTable: "CreditCard",
                        principalColumn: "IdCreditCard");
                    table.ForeignKey(
                        name: "FK_Invoice_Customer_IdCustomer",
                        column: x => x.IdCustomer,
                        principalTable: "Customer",
                        principalColumn: "IdCustomer",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoice_InvoiceStatus_IdInvoiceStatus",
                        column: x => x.IdInvoiceStatus,
                        principalTable: "InvoiceStatus",
                        principalColumn: "IdInvoiceStatus",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoice_PaymentType_IdPaymentType",
                        column: x => x.IdPaymentType,
                        principalTable: "PaymentType",
                        principalColumn: "IdPaymentType",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invoice_User_IdUser",
                        column: x => x.IdUser,
                        principalTable: "User",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductSupplier",
                columns: table => new
                {
                    IdProduct = table.Column<int>(type: "int", nullable: false),
                    IdSupplier = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSupplier", x => new { x.IdProduct, x.IdSupplier });
                    table.ForeignKey(
                        name: "FK_ProductSupplier_Product_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "Product",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductSupplier_Supplier_IdSupplier",
                        column: x => x.IdSupplier,
                        principalTable: "Supplier",
                        principalColumn: "IdSupplier",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceItem",
                columns: table => new
                {
                    IdInvoice = table.Column<int>(type: "int", nullable: false),
                    LineNumber = table.Column<int>(type: "int", nullable: false),
                    IdProduct = table.Column<int>(type: "int", nullable: false),
                    IdTax = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceItem", x => new { x.IdInvoice, x.LineNumber });
                    table.ForeignKey(
                        name: "FK_InvoiceItem_Invoice_IdInvoice",
                        column: x => x.IdInvoice,
                        principalTable: "Invoice",
                        principalColumn: "IdInvoice",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceItem_Product_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "Product",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvoiceItem_Tax_IdTax",
                        column: x => x.IdTax,
                        principalTable: "Tax",
                        principalColumn: "IdTax",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "IdCategory", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Ropa" },
                    { 2, "Zapatos" },
                    { 3, "Bolsos" },
                    { 4, "Accesorios" },
                    { 5, "Ropa Deportiva" },
                    { 6, "Ropa Interior" },
                    { 7, "Joyería" },
                    { 8, "Cinturones" },
                    { 9, "Gorras y Sombreros" },
                    { 10, "Otros" }
                });

            migrationBuilder.InsertData(
                table: "CreditCard",
                columns: new[] { "IdCreditCard", "CreditCardName" },
                values: new object[,]
                {
                    { 1, "Visa" },
                    { 2, "Mastercard" },
                    { 3, "American Express" },
                    { 4, "Discover" },
                    { 5, "Diners Club" },
                    { 6, "JCB" }
                });

            migrationBuilder.InsertData(
                table: "InvoiceStatus",
                columns: new[] { "IdInvoiceStatus", "InvoiceStatusDescription" },
                values: new object[,]
                {
                    { 1, "Pendiente" },
                    { 2, "Pagada" },
                    { 3, "Anulada" }
                });

            migrationBuilder.InsertData(
                table: "PaymentType",
                columns: new[] { "IdPaymentType", "PaymentTypeDescription" },
                values: new object[,]
                {
                    { 1, "Efectivo" },
                    { 2, "Tarjeta de Crédito" },
                    { 3, "Tarjeta de Débito" },
                    { 4, "Transferencia Bancaria" },
                    { 5, "SINPE Móvil" },
                    { 6, "PayPal" }
                });

            migrationBuilder.InsertData(
                table: "Province",
                columns: new[] { "IdProvince", "ProvinceName" },
                values: new object[,]
                {
                    { 1, "San Jose" },
                    { 2, "Alajuela" },
                    { 3, "Heredia" },
                    { 4, "Cartago" },
                    { 5, "Puntarenas" },
                    { 6, "Guanacaste" },
                    { 7, "Limon" }
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "IdRole", "RoleName" },
                values: new object[,]
                {
                    { 1, "Administrador" },
                    { 2, "Vendedor" },
                    { 3, "Cliente" }
                });

            migrationBuilder.InsertData(
                table: "Tax",
                columns: new[] { "IdTax", "Percentage", "TaxName" },
                values: new object[,]
                {
                    { 1, 13m, "Impuesto de Ventas" },
                    { 2, 15m, "Impuesto Selectivo" }
                });

            migrationBuilder.InsertData(
                table: "Warehouse",
                columns: new[] { "IdWarehouse", "Address", "WarehouseName" },
                values: new object[,]
                {
                    { 1, "San José Centro", "Bodega Central" },
                    { 2, "Escazú, San José", "Sucursal Escazú" },
                    { 3, "Heredia Centro", "Sucursal Heredia" },
                    { 4, "Alajuela Centro", "Sucursal Alajuela" },
                    { 5, "Cartago Centro", "Sucursal Cartago" },
                    { 6, "San Carlos, Alajuela", "Centro de Distribución Norte" },
                    { 7, "Pérez Zeledón, San José", "Centro de Distribución Sur" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Category_CategoryName",
                table: "Category",
                column: "CategoryName");

            migrationBuilder.CreateIndex(
                name: "IX_CreditCard_CreditCardName",
                table: "CreditCard",
                column: "CreditCardName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customer_Email",
                table: "Customer",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customer_IdProvince",
                table: "Customer",
                column: "IdProvince");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_IdCreditCard",
                table: "Invoice",
                column: "IdCreditCard");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_IdCustomer",
                table: "Invoice",
                column: "IdCustomer");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_IdInvoiceStatus",
                table: "Invoice",
                column: "IdInvoiceStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_IdPaymentType",
                table: "Invoice",
                column: "IdPaymentType");

            migrationBuilder.CreateIndex(
                name: "IX_Invoice_IdUser",
                table: "Invoice",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItem_IdProduct",
                table: "InvoiceItem",
                column: "IdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceItem_IdTax",
                table: "InvoiceItem",
                column: "IdTax");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceStatus_InvoiceStatusDescription",
                table: "InvoiceStatus",
                column: "InvoiceStatusDescription",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentType_PaymentTypeDescription",
                table: "PaymentType",
                column: "PaymentTypeDescription",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_IdCategory",
                table: "Product",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_Product_IdWarehouse",
                table: "Product",
                column: "IdWarehouse");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSupplier_IdSupplier",
                table: "ProductSupplier",
                column: "IdSupplier");

            migrationBuilder.CreateIndex(
                name: "IX_Province_ProvinceName",
                table: "Province",
                column: "ProvinceName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Role_RoleName",
                table: "Role",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_Email",
                table: "Supplier",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_LegalEntityNumber",
                table: "Supplier",
                column: "LegalEntityNumber",
                unique: true,
                filter: "[LegalEntityNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Tax_TaxName",
                table: "Tax",
                column: "TaxName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_User_IdRole",
                table: "User",
                column: "IdRole");

            migrationBuilder.CreateIndex(
                name: "IX_User_Login",
                table: "User",
                column: "Login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_WarehouseName",
                table: "Warehouse",
                column: "WarehouseName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvoiceItem");

            migrationBuilder.DropTable(
                name: "ProductSupplier");

            migrationBuilder.DropTable(
                name: "Invoice");

            migrationBuilder.DropTable(
                name: "Tax");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "Supplier");

            migrationBuilder.DropTable(
                name: "CreditCard");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "InvoiceStatus");

            migrationBuilder.DropTable(
                name: "PaymentType");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "Warehouse");

            migrationBuilder.DropTable(
                name: "Province");

            migrationBuilder.DropTable(
                name: "Role");
        }
    }
}
