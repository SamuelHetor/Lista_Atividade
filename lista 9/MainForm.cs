/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 10:15
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lista_9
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
	{
    int[] numeros =
    {
        int.Parse(txt1.Text),
        int.Parse(txt2.Text),
        int.Parse(txt3.Text)
    };

    Array.Sort(numeros);
    Array.Reverse(numeros);

    lblresultado.Text = numeros[0] + " - " +
                        numeros[1] + " - " +
                        numeros[2];
		}
		
		
		
	}
}
}