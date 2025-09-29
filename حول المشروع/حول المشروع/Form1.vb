Public Class Form1
    Dim x, y, w, k As String
    Dim i As Integer

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        x = " هل تريد الخروج من المشروع ؟ "
        y = " تحذير "
        k = MsgBox(x, MsgBoxStyle.YesNo + MsgBoxStyle.Critical +
            MsgBoxStyle.MsgBoxRight, y)
        If k = 6 Then End
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        i = InputBox(" الرجاء ادخال عدد بين الصفر و 15", " صندوق الادخال ")
        If i >= 0 And i <= 15 Then
            Me.BackColor = System.Drawing.ColorTranslator.FromOle(QBColor(Val(i)))
        Else
            MsgBox(" الادخال خاطئ ", , " تنبية ")
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Randomize()
        Me.BackColor = System.Drawing.ColorTranslator.FromOle(RGB(Rnd() *
                        255, Rnd() * 255, Rnd() * 255))
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        w = Chr(13) + Chr(10)
        TextBox1.Text = " الحمدلله " + w + "  رب العالمين "
        Label1.Text = " الحمدلله " + w + " رب العالمين "
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        w = Chr(13) + Chr(10)
        x = " جامعة شبوة " + w
        x = x + "  كلية الحاسوب وتقنية المملومات  " + w
        x = x + " دبلوم الحاسب الالي " + w
        x = x + " اعداد الطالب سام عبدالله حبتور " + w
        x = x + " العام الدراسي 1447هـ "
        y = " حول المشروع "
        MsgBox(x, MsgBoxStyle.Information + MsgBoxStyle.MsgBoxRight, y)
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub
End Class
