using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Tutorial14.Controllers
{
    public class HomeController : Controller
    {
        SqlConnection myConnection = new SqlConnection(Globals.ConnectionString);
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Insert()
        {
            return View();
        }

        public ActionResult DoInsert(string name, string clubName, string age, string fee)
        {
            try
            {
                string sql = "Insert into ClubMembership (Name, ClubName, Age, Fee) Values ('"
                    + name + "', '" + clubName + "', " + age + ", " + fee + ")";
                SqlCommand myInsertCommand = new SqlCommand(sql, myConnection);

                myConnection.Open();
                int rowsAffected = myInsertCommand.ExecuteNonQuery();
                ViewBag.Message = "Success: " + rowsAffected + " rows added.";
            }
            catch (Exception err)
            {
                ViewBag.Message = "Error: " + err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Index");
        }


        public ActionResult Update()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DoUpdate(string id, string name, string clubName, string age, string fee)
        {
            if (string.IsNullOrWhiteSpace(id) || !int.TryParse(id, out int parsedId))
            {
                ViewBag.Message = "Please enter a valid ID.";
                // Preserve other fields for user convenience
                ViewBag.Name = name;
                ViewBag.ClubName = clubName;
                ViewBag.Age = age;
                ViewBag.Fee = fee;
                return View("Update");
            }

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(clubName) ||
                string.IsNullOrWhiteSpace(age) ||
                string.IsNullOrWhiteSpace(fee))
            {
                ViewBag.Message = "All fields are required.";
                ViewBag.ID = id;
                ViewBag.Name = name;
                ViewBag.ClubName = clubName;
                ViewBag.Age = age;
                ViewBag.Fee = fee;
                return View("Update");
            }

            if (!int.TryParse(age, out int parsedAge) || !decimal.TryParse(fee, out decimal parsedFee))
            {
                ViewBag.Message = "Age must be a valid number and Fee must be a valid decimal.";
                ViewBag.ID = id;
                ViewBag.Name = name;
                ViewBag.ClubName = clubName;
                ViewBag.Age = age;
                ViewBag.Fee = fee;
                return View("Update");
            }

            try
            {
                string sql = $"UPDATE ClubMembership SET Name='{name}', ClubName='{clubName}', Age={parsedAge}, Fee={parsedFee} WHERE ID={parsedId}";
                SqlCommand updateCmd = new SqlCommand(sql, myConnection);

                myConnection.Open();
                int rowsAffected = updateCmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                    ViewBag.Message = $"Success: {rowsAffected} record(s) updated.";
                else
                    ViewBag.Message = $"No member found with ID {parsedId}.";

                // Optionally clear fields on success:
                ViewBag.ID = null;
                ViewBag.Name = null;
                ViewBag.ClubName = null;
                ViewBag.Age = null;
                ViewBag.Fee = null;
            }
            catch (Exception err)
            {
                ViewBag.Message = "Error: " + err.Message;
                ViewBag.ID = id;
                ViewBag.Name = name;
                ViewBag.ClubName = clubName;
                ViewBag.Age = age;
                ViewBag.Fee = fee;
            }
            finally
            {
                myConnection.Close();
            }

            return View("Update");
        }







        public ActionResult Delete()
        {
            return View();
        }

        public ActionResult DoDelete(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !int.TryParse(id, out int parsedId))
            {
                ViewBag.Message = "Please enter a valid ID.";
                return View("Delete");
            }

            try
            {
                string sql = "DELETE FROM ClubMembership WHERE ID = " + parsedId;
                SqlCommand myDeleteCommand = new SqlCommand(sql, myConnection);

                myConnection.Open();
                int rowsAffected = myDeleteCommand.ExecuteNonQuery();

                if (rowsAffected > 0)
                    ViewBag.Message = $"Success: {rowsAffected} record(s) deleted.";
                else
                    ViewBag.Message = $"No member found with ID {parsedId}.";
            }
            catch (Exception err)
            {
                ViewBag.Message = "Error: " + err.Message;
            }
            finally
            {
                myConnection.Close();
            }
            return View("Delete");
        }


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}