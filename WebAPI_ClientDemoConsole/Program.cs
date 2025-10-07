using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace WebAPI_ClientDemoConsole
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Base URL of the Web API 
            string apiUrl = "http://localhost:5064/api/Student/getall";

            HttpClient client = new HttpClient();

            try
            {
                Console.WriteLine("Fetching students from the Web API...");

               
                List<Student> students = await client.GetFromJsonAsync<List<Student>>(apiUrl);

                if (students != null && students.Count > 0)
                {
                    Console.WriteLine("List of Students:");

                    foreach (var student in students)
                    {
                        Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Course: {student.Course}");
                    }
                }
                else
                {
                    Console.WriteLine("No students found.");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("API error: " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unknown error: " + e.Message);
            }
        }
    }
}
