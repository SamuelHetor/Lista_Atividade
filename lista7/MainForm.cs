/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 11:12
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista7
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void Button1Click(object sender, EventArgs e)
		{
	
    int numero;
    string resultado = "";

    numero = int.Parse(txtnumero.Text);

    if (numero % 10 == 0)
    {
        resultado += "Divisível por 10\n";
    }

    if (numero % 5 == 0)
    {
        resultado += "Divisível por 5\n";
    }

    if (numero % 2 == 0)
    {
        resultado += "Divisível por 2\n";
    }

    if (resultado == "")
    {
        resultado = "Não é divisível por 10, 5 ou 2";
    }

    lblresultado.Text = resultado;
		}
	}
}
