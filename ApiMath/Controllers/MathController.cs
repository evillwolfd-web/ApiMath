using Microsoft.AspNetCore.Mvc;
using I_207;

namespace ApiMath.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {
         I_207.Math clsMathService = new I_207.Math ();

        [HttpGet("Math_Addi")]

        public double Exm1(double number1, double number2) => clsMathService.Addi(number1, number2);

        [HttpGet("Math_Sub")]
        public double Exm2(double number1, double number2) => clsMathService.Sub(number1, number2);

        [HttpGet("Math_Div")]
        public double Exm3(double number1, double number2) => clsMathService.Div(number1, number2);

        [HttpGet("Math_Multy")]
        public double Exm4(double number1, double number2) => clsMathService.Multy(number1, number2);

        [HttpGet("Math_Cent")]
        public double Exm5(double number1, double number2) => clsMathService.Cent(number1, number2);

        [HttpGet("Math_Rema")]
        public double Exm7(double number1, double number2) => clsMathService.Rema(number1, number2);

        [HttpGet("Math_ReCent")]
        public double Exm11(double part, double cent) => clsMathService.ReCent(part, cent);

        [HttpPost("Math_Sum")]
        public double Exm6(double[] arr, double count) => clsMathService.Sum(arr,count);

        [HttpPost("Math_Min")]
        public double Exm8(double[] arr, double count) => clsMathService.Min(arr, count);

        [HttpPost("Math_Max")]
        public double Exm9(double[] arr, double count) => clsMathService.Max(arr, count);

        [HttpPost("Math_Average")]
        public double Exm10(double[] arr, double count) => clsMathService.Average(arr, count); 
    }
}
