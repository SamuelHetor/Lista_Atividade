/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 22/06/2026
 * Time: 11:26
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista_11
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
	 double a, b, c, delta, x1, x2;

    a = Convert.ToDouble(txta.Text);
    b = Convert.ToDouble(txtb.Text);
    c = Convert.ToDouble(txtc.Text);

    delta = (b * b) - (4 * a * c);

    if (delta < 0)
    {
        lblResultado.Text = "Não possui raízes reais.";
    }
    else
    {
        x1 = (-b + Math.Sqrt(delta)) / (2 * a);
        x2 = (-b - Math.Sqrt(delta)) / (2 * a);

        lblResultado.Text = "X1 = " + x1 + " | X2 = " + x2;
		}
	}
}
}