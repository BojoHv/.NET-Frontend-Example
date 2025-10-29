using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyPCStore_2101561075.Pages.Clients;
using System.Data.SqlClient;

namespace MyPCStore_2101561075.Pages
{
    public class ContactsModel : PageModel
    {
        public EmailInfo emailInfo = new EmailInfo();
        public String errorMessage = "";
        public String successMessage = "";
        public void OnGet()
        {

        }

        public void OnPost()
        {
            emailInfo.name = Request.Form["name"];
            emailInfo.email = Request.Form["email"];
            emailInfo.message = Request.Form["message"];

            if (emailInfo.name.Length == 0 || emailInfo.email.Length == 0 || emailInfo.message.Length == 0)
            {
                errorMessage = "All the fields are required";
                return;
            }

            try
            {
                String connectionString = "Data Source=localhost;Initial Catalog=MyPCStore;Integrated Security=True";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    String sql = "INSERT INTO emails " +
                        "(name, email, message) VALUES " +
                        "(@name, @email, @message);";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", emailInfo.name);
                        command.Parameters.AddWithValue("@email", emailInfo.email);
                        command.Parameters.AddWithValue("@message", emailInfo.message);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            emailInfo.name = "";
            emailInfo.email = "";
            emailInfo.message = "";
            successMessage = "Message Received";

            Response.Redirect("/Contacts");
        }
    }
    public class EmailInfo
    {
        public String id;
        public String name;
        public String email;
        public String message;
        public String created_at;
    }
}
