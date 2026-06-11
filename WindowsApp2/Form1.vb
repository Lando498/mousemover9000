Imports Microsoft.VisualBasic.Devices

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.KeyPreview = True
        Me.ActiveControl = Nothing
    End Sub
    Private Sub up_Click(sender As Object, e As EventArgs) Handles up.Click
        Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y - 10)
    End Sub

    Private Sub down_Click(sender As Object, e As EventArgs) Handles down.Click
        Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y + 10)
    End Sub

    Private Sub left_Click(sender As Object, e As EventArgs) Handles left.Click
        Cursor.Position = New Point(Cursor.Position.X - 10, Cursor.Position.Y)
    End Sub

    Private Sub right_Click(sender As Object, e As EventArgs) Handles right.Click
        Cursor.Position = New Point(Cursor.Position.X + 10, Cursor.Position.Y)
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Up Then
            Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y - 10)
            e.SuppressKeyPress = True
            e.Handled = True
        ElseIf e.KeyCode = Keys.Down Then
            Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y + 10)
            e.SuppressKeyPress = True
            e.Handled = True
        ElseIf e.KeyCode = Keys.Left Then
            Cursor.Position = New Point(Cursor.Position.X - 10, Cursor.Position.Y)
            e.SuppressKeyPress = True
            e.Handled = True
        ElseIf e.KeyCode = Keys.Right Then
            Cursor.Position = New Point(Cursor.Position.X + 10, Cursor.Position.Y)
            e.SuppressKeyPress = True
            e.Handled = True
        End If
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Up Then
            Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y - 10)
            Return True
        ElseIf keyData = Keys.Down Then
            Cursor.Position = New Point(Cursor.Position.X, Cursor.Position.Y + 10)
            Return True
        ElseIf keyData = Keys.Left Then
            Cursor.Position = New Point(Cursor.Position.X - 10, Cursor.Position.Y)
            Return True
        ElseIf keyData = Keys.Right Then
            Cursor.Position = New Point(Cursor.Position.X + 10, Cursor.Position.Y)
            Return True
        End If

        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function
End Class
