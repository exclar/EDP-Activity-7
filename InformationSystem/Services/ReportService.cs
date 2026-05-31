using System.Data;
using InformationSystem.Data;
using MySqlConnector;

namespace InformationSystem.Services;

internal sealed class ReportService
{
    public DataTable LoadSalesReport()
    {
        const string sql = """
            SELECT order_id, order_date, customer_name, product_name, quantity, unit_price, line_total
            FROM vw_sales_report
            ORDER BY order_date DESC, order_id
            """;
        return Fill(sql);
    }

    public DataTable LoadInventoryReport()
    {
        const string sql = """
            SELECT product_id, product_name, category_name, price, stock_quantity, stock_status
            FROM vw_product_inventory
            ORDER BY product_name
            """;
        return Fill(sql);
    }

    public DataTable LoadCustomerOrdersReport()
    {
        const string sql = """
            SELECT customer_id, customer_name, order_id, order_date, status
            FROM vw_customer_orders
            ORDER BY order_date DESC
            """;
        return Fill(sql);
    }

    private static DataTable Fill(string sql)
    {
        using var conn = DatabaseConnection.CreateConnection();
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var adapter = new MySqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }
}
