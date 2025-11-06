Public Class exer1
    Private Sub exer1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim nom As String = InputBox("Veuillez entrer votre nom :", "Saisie de nom")
        Dim ageText As String = InputBox("Veuillez entrer votre âge :", "Saisie d'âge")
        Dim age As Integer

        If Integer.TryParse(ageText, age) Then
            MessageBox.Show("Bonjour " & nom & ", vous avez " & age & " ans")
        Else
            MessageBox.Show("Erreur : l'âge doit être un nombre !")
        End If
    End Sub
End Class
