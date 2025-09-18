Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Populate ComboBox with courses
        ComboBox1.Items.AddRange(New String() {
            "BSIT", "BSHRM", "BSA", "BEED",
            "BSED", "BSBA", "BSMT", "BSCE"
        })

        ResetForm()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Get entered name
        Dim studentName As String = ""
        If TextBox1.Text.Trim() <> "" Then
            studentName = TextBox1.Text.Trim()
        Else
            studentName = "No name entered"
        End If

        ' Get selected course
        Dim selectedCourse As String = ""
        If ComboBox1.SelectedIndex <> -1 Then
            selectedCourse = ComboBox1.SelectedItem.ToString()
        Else
            selectedCourse = "No course selected"
        End If

        ' Get selected hobbies
        Dim hobbies As String = ""
        If CheckBox1.Checked Then hobbies &= "Reading "
        If CheckBox2.Checked Then hobbies &= "Online Game"
        If CheckBox3.Checked Then hobbies &= "Crocheting"
        If hobbies = "" Then hobbies = "No hobbies selected"

        ' Get selected gender
        Dim gender As String = ""
        If RadioButton1.Checked Then
            gender = "Male"
        ElseIf RadioButton2.Checked Then
            gender = "Female"
        Else
            gender = "No gender selected"
        End If

        ' Display results in Labels
        Label4.Text = "Name: " & studentName
        Label1.Text = "Course: " & selectedCourse
        Label2.Text = "Hobbies: " & hobbies
        Label3.Text = "Gender: " & gender

        ' Show popup message
        Dim message As String = "Name: " & studentName & vbCrLf &
                                "Course: " & selectedCourse & vbCrLf &
                                "Hobbies: " & hobbies & vbCrLf &
                                "Gender: " & gender
        MessageBox.Show(message, "Your Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Reset form after popup
        ResetForm()
    End Sub

    Private Sub ResetForm()
        ' Clear inputs
        TextBox1.Clear()
        ComboBox1.SelectedIndex = -1
        CheckBox1.Checked = False
        CheckBox2.Checked = False
        CheckBox3.Checked = False
        RadioButton1.Checked = False
        RadioButton2.Checked = False

        ' Reset labels
        Label4.Text = "Name: "
        Label1.Text = "Course: "
        Label2.Text = "Hobbies: "
        Label3.Text = "Gender: "
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub
End Class