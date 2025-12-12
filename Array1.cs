namespace WinForm.Array
{
    public partial class Array1 : Form
    {
        public Array1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = textBox1.Lines; //คำสั่งเก็บข้อมูลจาก TextBox แต่ละบรรทัดลงใน Array
            int[] numbers = new int[data.Length]; //ประกาศตัวแปร Array สำหรับเก็บข้อมูลตัวเลข
            for (int i = 0; i < data.Length; i++)
            {
                if (int.TryParse(data[i], out int number))
                {
                    numbers[i] = number; //แปลงข้อมูลจาก String เป็น Integer แล้วเก็บลงใน Array
                }
                else
                {
                    numbers[1] = 0;

                }


            }
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++) //คำสั่งวนลูปเพื่อบวกค่าตัวเลขใน Array
            {
                sum += numbers[i]; // รวมค่าเข้าไป Array
            }
            //คำนวณหา ค่าเฉลี่ย
            //double average = (double)sum / numbers.Length;
            double average = Convert.ToDouble(sum) / numbers.Length;
            // หาค่าต่ำสุด
            int min = numbers.Min();
            // หาค่าสูงสุด
            int High = numbers.Max();
            //แสดงผลลัพธ์
            lblCount.Text = "จำนวนข้อมูล: " + numbers.Length;
            lblSum.Text = "ผลรวม: " + sum;
            lblAverage.Text = "ค่าเฉลี่ย: " + average.ToString("F2");
            lblLow.Text = "ค่าน้อยสุด: " + min;
            lblHigh.Text = "ค่ามากสุด: " + High;

        }

        private void lblArray_Click(object sender, EventArgs e)
        {
            string[,] data = new string[7, 3]
            {
                {"พงษ์ศธร","ตี๋","สกลนคร"},
                {"ณัฐภูมิ","นาน๊อต","หนองคาย"},
                {"พรรธิดา","เพลง","หนองคาย"},
                {"วิชชิระ","เสน็ค","อุดรธานี"},
                {"ภูริณัฐ","ทีนนี่","อุดรธานี"},
                {"ทศพล","อ๊อฟฟี่","บึงกาฬ"},
                {"ขวัญศิริ","หยกเหยก","บึงกาฬ"}

            };
            int rows = data.GetLength(0); //จำนวนแถว
            int cols = data.GetLength(1); //จำนวนคอลัมน์
            string result = "";

            for (int i = 0; i < rows; i++) //วนลูปแถว
            {
                result += "ข้อมูลแถวที่ : " + (i + 1) + " ";
                result += "ชื่อจริง : " + data[i, 0] + ", ";
                result += "ชื่อเล่น : " + data[i, 1] + ",";
                result += "จังหวัด : " + data[i, 2] + Environment.NewLine;

            }
            //MessageBox.Show(result, "ข้อมูลใน Array 2 มิติ");
            textBox2.Text = result;
        }

        
    }
}
