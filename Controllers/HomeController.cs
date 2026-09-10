using Microsoft.AspNetCore.Mvc;

namespace Suphitchaya_0301_L3.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Lab2()
        {
            return View();
        }

        public IActionResult Promotions()
        {
            return View();
        }
    }
}








// using System.Diagnostics;
// using Microsoft.AspNetCore.Mvc;
// using Suphitchaya_0301_L3.Models;

// namespace Suphitchaya_0301_L3.Controllers;

// public class HomeController : Controller
// {
//     public IActionResult Index()
//     {
//         return View();
//     }

//     public IActionResult Privacy()
//     {
//         return View();
//     }

//     public IActionResult Lab2()
//     {
//         // ประกาศตัวแปร ชื่อ--นามสกุล-ห้อง-ชั้นปี-ภาษาที่ถนัด
//         String Name, Lastname, Class, Year, Language, Grade;
//         Name = "Suphitchaya";
//         Lastname = "Chuenchom";
//         Class = "L003";
//         Year = "3";
//         Language = "html";
//         Grade = "";

//         // ประกาศตัวแปรเก็บคะแนนชิ้นงาน 10 ครั้ง และผลรวมของคะแนนงานทั้งหมด
//         int num1, num2, num3, num4, num5, num6, num7, num8, num9, num10, Sum;
//         num1 = 10;
//         num2 = 6;
//         num3 = 10;
//         num4 = 7;
//         num5 = 3;
//         num6 = 9;
//         num7 = 2;
//         num8 = 10;
//         num9 = 4;
//         num10 = 7;
//         Sum = num1 + num2 + num3 + num4 + num5 + num6 + num7 + num8 + num9 + num10;

//         // คำนวณเกรดตามผลรวมของคะแนน
//         if (Sum >= 80)
//         {
//             Grade = "A";
//         }
//         else if (Sum >= 76)
//         {
//             Grade = "B+";
//         }
//         else if (Sum >= 70)
//         {
//             Grade = "B";
//         }
//         else if (Sum >= 66)
//         {
//             Grade = "C+";
//         }
//         else if (Sum >= 60)
//         {
//             Grade = "C";
//         }
//         else if (Sum >= 56)
//         {
//             Grade = "D+";
//         }
//         else if (Sum >= 50)
//         {
//             Grade = "D";
//         }
//         else
//         {
//             Grade = "F";
//         }

//         ViewBag.Name = Name;
//         ViewBag.Lastname = Lastname;
//         ViewBag.Class = Class;
//         ViewBag.Year = Year;
//         ViewBag.Language = Language;

//         ViewBag.Num1 = num1;
//         ViewBag.Num2 = num2;
//         ViewBag.Num3 = num3;
//         ViewBag.Num4 = num4;
//         ViewBag.Num5 = num5;
//         ViewBag.Num6 = num6;
//         ViewBag.Num7 = num7;
//         ViewBag.Num8 = num8;
//         ViewBag.Num9 = num9;
//         ViewBag.Num10 = num10;

//         ViewBag.Sum = Sum;
//         ViewBag.Grade = Grade;

//         // ตรวจสอบว่ามีชิ้นงานใดที่ได้คะแนนน้อยกว่า 5 หรือไม่ และเก็บข้อความแจ้งเตือนลงใน ViewBag.LowWork
//         if (Grade == "F")
//         {
//             ViewBag.LowWork = new List<string>();

//             if (num1 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 1 ได้ " + num1 + " คะแนน");

//             if (num2 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 2 ได้ " + num2 + " คะแนน");

//             if (num3 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 3 ได้ " + num3 + " คะแนน");

//             if (num4 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 4 ได้ " + num4 + " คะแนน");

//             if (num5 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 5 ได้ " + num5 + " คะแนน");

//             if (num6 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 6 ได้ " + num6 + " คะแนน");

//             if (num7 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 7 ได้ " + num7 + " คะแนน");

//             if (num8 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 8 ได้ " + num8 + " คะแนน");

//             if (num9 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 9 ได้ " + num9 + " คะแนน");

//             if (num10 < 5)
//                 ViewBag.LowWork.Add("ชิ้นงานครั้งที่ 10 ได้ " + num10 + " คะแนน");
//         }

//         // char Grade = 'A';
//         // String Name, Lastname;
//         // Name = "Suphitchaya";
//         // Lastname = "Chuenchom";
//         // int T, Y, A, Sum;
//         // T = 49;
//         // Y = 49;
//         // A = 2;
//         // Sum = Y + A;
//         // ViewBag.Sum = Sum;
//         // if (Sum > 49)
//         // {
//         //     ViewBag.Result = "คุณมีหุ้นมากกว่า" ;
//         // }
//         // if (Sum > 40)
//         // {
//         //     ViewBag.Result = "มีค่ามากกว่า 40" ;
//         // }
//         // else
//         // {
//         //     ViewBag.Result = "เงื่อนไขเป็นเท็จ" ;
//         // }
//         return View();
//     }


//     [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//     public IActionResult Error()
//     {
//         return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//     }
// }
