using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examenmnn
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {byte nota1 =byte.Parse (textBox1.Text)//aqui estamos guarda una variable utilizando nuestro TextBox 
         byte nota2 =byte.Parse (textBox2.Text)// aqui estamos guarda una variable utilizando nuestro TextBox  
         byte nota3 = byte.Parse (textBox3.Text)// aqui estamos guardando una variable utilizando nuestro TextBox  
        byte nota4 =byte.Parse (textBox4.Text) // aqui estamos guardando una variable utilizando nuestro Textbox 
        float promedio = nota1 + nota2 + nota3 + nota4) / 3)¡// esta es la formula de nueswtro promedio 
         MessageBox . Show ("el resultado es " + promedio // muestra el mensaje en pantalla 