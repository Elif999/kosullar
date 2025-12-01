namespace WinFormsApp31
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int bas, bit;
            bas = Convert.ToInt32(textBox1.Text);
            bit = Convert.ToInt32(textBox2.Text);

            for (int i = bas; i <= bit; i++)
            {
                if (i % 3 == 0)
                {
                    listBox1.Items.Add(i.ToString());
                }

                /*
                                Deðiþken Tanýmlamalarý:
  int bas, bit, sonuc;
  bas: Kullanýcýnýn girdiði baþlangýç deðeri.
  bit: Kullanýcýnýn girdiði bitiþ deðeri.
  sonuc: Bu deðiþken kodda kullanýlmýyor, bu yüzden gereksiz görünüyor.
  Kullanýcý Girdilerini Alma:

  bas = Convert.ToInt32(textBox1.Text);
  bit = Convert.ToInt32(textBox2.Text);
  textBox1 ve textBox2 adlý metin kutularýndan kullanýcýdan alýnan deðerler,
  int türüne dönüþtürülerek bas ve bit deðiþkenlerine atanýyor. 
  Bu, baþlangýç ve bitiþ deðerlerini temsil ediyor.
  Döngü ile Sayýlarý Kontrol Etme:
  for (int i = bas; i <= bit; i++)
  {
      if (i % 3 == 0)
      {
          listBox1.Items.Add(i.ToString());
      }
  }
  for döngüsü, bas deðerinden baþlayarak bit deðerine kadar (her iki deðer de dahil) döner.
  Her döngü adýmýnda, i deðiþkeninin 3'e tam bölünüp bölünmediði kontrol edilir (i % 3 == 0).
  Eðer i 3'e tam bölünüyorsa, bu sayý listBox1 adlý liste kutusuna eklenir.
  i.ToString() ifadesi, i deðerini string (metin) formatýna dönüþtürerek
  liste kutusuna eklenmesini saðlar.
  Özet
  Bu kod, kullanýcýdan iki sayý alýr ve bu iki sayý arasýndaki (dahil) 3'e tam bölünebilen tüm sayýlarý
  bir liste kutusuna ekler. Örneðin, kullanýcý 1 ve 10 deðerlerini girerse,
  liste kutusunda 3, 6 ve 9 sayýlarý görünecektir.

                */
            }
        }
    }
}
