Public Class Form4
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Timer1.Enabled = True

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Timer2.Enabled = True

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
        Label9.Text -= 1
        If Button1.Visible = False And Button8.Visible = False Then
            Timer1.Stop()
            Timer8.Stop()
            Button1.Visible = False
            Button8.Visible = False

        End If
        If Button2.Visible = False And Button7.Visible = False Then
            Timer2.Stop()
            Timer7.Stop()
            Button2.Visible = False
            Button7.Visible = False

        End If

        If Button3.Visible = False And Button6.Visible = False Then
            Timer3.Stop()
            Timer6.Stop()
            Button3.Visible = False
            Button6.Visible = False

        End If

        If Button4.Visible = False And Button5.Visible = False Then
            Timer4.Stop()
            Timer5.Stop()
            Button4.Visible = False
            Button5.Visible = False

        End If

        If Button1.Visible = False And Button2.Visible = False And Button3.Visible = False And Button4.Visible = False And Button5.Visible = False And Button6.Visible = False And Button7.Visible = False And Button8.Visible = False Then
            Timer9.Stop()
            MessageBox.Show("احسنت، لقد انهيت المستوى")
            Button10.Enabled = True
        Else
            Button10.Enabled = False
        End If
        If Label9.Text = 0 Then
            Timer9.Stop()
            MessageBox.Show("انتهاء الوقت 

اعد المحاوله")
            Form2.Show()
            Me.Close()

        End If
    End Sub

    Private Sub Timer10_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer11_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer12_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Form2.Show()
        Me.Close()

    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Form5.Show()
        Me.Close()

    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer9.Start()

    End Sub
End Class