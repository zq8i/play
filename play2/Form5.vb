Public Class Form5
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer17.Start()

    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click

    End Sub

    Private Sub PictureBox13_Click(sender As Object, e As EventArgs) Handles PictureBox13.Click

    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Timer2.Enabled = True

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Timer1.Enabled = True

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Timer3.Enabled = True
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Timer4.Enabled = True
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Timer5.Enabled = True
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Timer6.Enabled = True
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Timer7.Enabled = True
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Timer8.Enabled = True
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Timer9.Enabled = True
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Timer10.Enabled = True
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Timer11.Enabled = True
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Timer12.Enabled = True
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Timer13.Enabled = True
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Timer14.Enabled = True
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        Timer15.Enabled = True
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        Timer16.Enabled = True
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Button1.Visible = False
        PictureBox1.Visible = True
        Label1.Text += 1
        If Label1.Text = 4 Then
            Button1.Visible = True
            PictureBox1.Visible = False
            Timer1.Stop()
            Label1.Text = 0


        End If
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Button2.Visible = False
        PictureBox2.Visible = True
        Label2.Text += 1
        If Label2.Text = 4 Then
            Button2.Visible = True
            PictureBox2.Visible = False
            Timer2.Stop()
            Label2.Text = 0
        End If
    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        Button3.Visible = False
        PictureBox3.Visible = True
        Label3.Text += 1
        If Label3.Text = 4 Then
            Button3.Visible = True
            PictureBox3.Visible = False
            Timer3.Stop()
            Label3.Text = 0
        End If
    End Sub

    Private Sub Timer4_Tick(sender As Object, e As EventArgs) Handles Timer4.Tick
        Button4.Visible = False
        PictureBox4.Visible = True
        Label4.Text += 1
        If Label4.Text = 4 Then
            Button4.Visible = True
            PictureBox4.Visible = False
            Timer4.Stop()
            Label4.Text = 0
        End If
    End Sub

    Private Sub Timer5_Tick(sender As Object, e As EventArgs) Handles Timer5.Tick
        Button5.Visible = False
        PictureBox5.Visible = True
        Label5.Text += 1
        If Label5.Text = 4 Then
            Button5.Visible = True
            PictureBox5.Visible = False
            Timer5.Stop()
            Label5.Text = 0
        End If
    End Sub

    Private Sub Timer6_Tick(sender As Object, e As EventArgs) Handles Timer6.Tick
        Button6.Visible = False
        PictureBox6.Visible = True
        Label6.Text += 1
        If Label6.Text = 4 Then
            Button6.Visible = True
            PictureBox6.Visible = False
            Timer6.Stop()
            Label6.Text = 0
        End If
    End Sub

    Private Sub Timer7_Tick(sender As Object, e As EventArgs) Handles Timer7.Tick
        Button7.Visible = False
        PictureBox7.Visible = True
        Label7.Text += 1
        If Label7.Text = 4 Then
            Button7.Visible = True
            PictureBox7.Visible = False
            Timer7.Stop()
            Label7.Text = 0
        End If
    End Sub

    Private Sub Timer8_Tick(sender As Object, e As EventArgs) Handles Timer8.Tick
        Button8.Visible = False
        PictureBox8.Visible = True
        Label8.Text += 1
        If Label8.Text = 4 Then
            Button8.Visible = True
            PictureBox8.Visible = False
            Timer8.Stop()
            Label8.Text = 0
        End If
    End Sub

    Private Sub Timer9_Tick(sender As Object, e As EventArgs) Handles Timer9.Tick
        Button9.Visible = False
        PictureBox9.Visible = True
        Label9.Text += 1
        If Label9.Text = 4 Then
            Button9.Visible = True
            PictureBox9.Visible = False
            Timer9.Stop()
            Label9.Text = 0
        End If
    End Sub

    Private Sub Timer10_Tick(sender As Object, e As EventArgs) Handles Timer10.Tick
        Button10.Visible = False
        PictureBox10.Visible = True
        Label10.Text += 1
        If Label10.Text = 4 Then
            Button10.Visible = True
            PictureBox10.Visible = False
            Timer10.Stop()
            Label10.Text = 0
        End If
    End Sub

    Private Sub Timer11_Tick(sender As Object, e As EventArgs) Handles Timer11.Tick
        Button11.Visible = False
        PictureBox11.Visible = True
        Label11.Text += 1
        If Label11.Text = 4 Then
            Button11.Visible = True
            PictureBox11.Visible = False
            Timer11.Stop()
            Label11.Text = 0
        End If
    End Sub

    Private Sub Timer12_Tick(sender As Object, e As EventArgs) Handles Timer12.Tick
        Button12.Visible = False
        PictureBox12.Visible = True
        Label12.Text += 1
        If Label12.Text = 4 Then
            Button12.Visible = True
            PictureBox12.Visible = False
            Timer12.Stop()
            Label12.Text = 0
        End If
    End Sub

    Private Sub Timer13_Tick(sender As Object, e As EventArgs) Handles Timer13.Tick
        Button13.Visible = False
        PictureBox13.Visible = True
        Label13.Text += 1
        If Label13.Text = 4 Then
            Button13.Visible = True
            PictureBox13.Visible = False
            Timer13.Stop()
            Label13.Text = 0
        End If
    End Sub

    Private Sub Timer14_Tick(sender As Object, e As EventArgs) Handles Timer14.Tick
        Button14.Visible = False
        PictureBox14.Visible = True
        Label14.Text += 1
        If Label14.Text = 4 Then
            Button14.Visible = True
            PictureBox14.Visible = False
            Timer14.Stop()
            Label14.Text = 0
        End If
    End Sub

    Private Sub Timer15_Tick(sender As Object, e As EventArgs) Handles Timer15.Tick
        Button15.Visible = False
        PictureBox15.Visible = True
        Label15.Text += 1
        If Label15.Text = 4 Then
            Button15.Visible = True
            PictureBox15.Visible = False
            Timer15.Stop()
            Label15.Text = 0
        End If
    End Sub

    Private Sub Timer16_Tick(sender As Object, e As EventArgs) Handles Timer16.Tick
        Button16.Visible = False
        PictureBox16.Visible = True
        Label16.Text += 1
        If Label16.Text = 4 Then
            Button16.Visible = True
            PictureBox16.Visible = False
            Timer16.Stop()
            Label16.Text = 0
        End If
    End Sub

    Private Sub Timer17_Tick(sender As Object, e As EventArgs) Handles Timer17.Tick
        Label17.Text -= 1
        If Button1.Visible = False And Button13.Visible = False Then
            Timer1.Stop()
            Timer13.Stop()
            Button1.Visible = False
            Button13.Visible = False

        End If

        If Button2.Visible = False And Button6.Visible = False Then
            Timer2.Stop()
            Timer6.Stop()
            Button2.Visible = False
            Button6.Visible = False

        End If
        If Button3.Visible = False And Button11.Visible = False Then
            Timer3.Stop()
            Timer11.Stop()
            Button3.Visible = False
            Button11.Visible = False

        End If
        If Button4.Visible = False And Button5.Visible = False Then
            Timer4.Stop()
            Timer5.Stop()
            Button4.Visible = False
            Button5.Visible = False

        End If
        If Button7.Visible = False And Button15.Visible = False Then
            Timer7.Stop()
            Timer15.Stop()
            Button7.Visible = False
            Button15.Visible = False

        End If

        If Button8.Visible = False And Button10.Visible = False Then
            Timer8.Stop()
            Timer10.Stop()
            Button8.Visible = False
            Button10.Visible = False

        End If
        If Button9.Visible = False And Button12.Visible = False Then
            Timer9.Stop()
            Timer12.Stop()
            Button9.Visible = False
            Button12.Visible = False

        End If
        If Button16.Visible = False And Button14.Visible = False Then
            Timer16.Stop()
            Timer14.Stop()
            Button16.Visible = False
            Button14.Visible = False

        End If
        If Button1.Visible = False And Button2.Visible = False And Button3.Visible = False And Button4.Visible = False And Button5.Visible = False And Button6.Visible = False And Button7.Visible = False And Button8.Visible = False And Button9.Visible = False And Button10.Visible = False And Button11.Visible = False And Button12.Visible = False And Button13.Visible = False And Button14.Visible = False And Button15.Visible = False And Button16.Visible = False Then
            Timer17.Stop()
            MessageBox.Show("احسنت،  لقد انهيت المستوى")
            Button18.Enabled = True
        Else
            Button18.Enabled = False
        End If
        If Label17.Text = 0 Then
            Timer17.Stop()
            MessageBox.Show("انتهاء الوقت

اعد المحاوله")
            Form2.Show()
            Me.Close()

        End If
    End Sub

    Private Sub Timer18_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer19_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer20_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer21_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer22_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer23_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer24_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        Form2.Show()
        Me.Close()

    End Sub

    Private Sub Button33_Click(sender As Object, e As EventArgs) Handles Button18.Click
        Form6.Show()
        Me.Close()

    End Sub
End Class