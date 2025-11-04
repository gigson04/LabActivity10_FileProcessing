Imports System.IO

Public Class Form1


    Dim filePath As String = "numbers.txt"

    Private Sub ButtonWrite_Click(sender As Object, e As EventArgs) Handles ButtonWrite.Click
        Dim number As String = TextBox1.Text.Trim()

        If number = "" Then
            MessageBox.Show("Please enter a number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using writer As StreamWriter = New StreamWriter(filePath, True)
                writer.WriteLine(number)
            End Using

            MessageBox.Show("Number saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TextBox1.Clear()

        Catch ex As Exception
            MessageBox.Show("Error writing to file: " & ex.Message)
        End Try
    End Sub

    Private Sub ButtonRead_Click(sender As Object, e As EventArgs) Handles ButtonRead.Click
        ListBox1.Items.Clear()

        If File.Exists(filePath) Then
            Try
                Dim numbers() As String = File.ReadAllLines(filePath)

                For Each num As String In numbers
                    ListBox1.Items.Add(num)
                Next

            Catch ex As Exception
                MessageBox.Show("Error reading file: " & ex.Message)
            End Try
        Else
            MessageBox.Show("File not found! Please write numbers first.")
        End If
    End Sub

    Private Sub ButtonSort_Click(sender As Object, e As EventArgs) Handles ButtonSort.Click
        If ListBox1.Items.Count = 0 Then
            MessageBox.Show("Please read numbers first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim numList As New List(Of Integer)

            For Each item As String In ListBox1.Items
                Dim num As Integer = Integer.Parse(item)
                numList.Add(num)
            Next

            numList.Sort()


            ListBox1.Items.Clear()


            For Each num In numList
                ListBox1.Items.Add(num.ToString())
            Next
            MessageBox.Show("Numbers sorted successfully!", "Sorted", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception

            MessageBox.Show("Error sorting numbers: " & ex.Message)
        End Try
    End Sub


End Class

