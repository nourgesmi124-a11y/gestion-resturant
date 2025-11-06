Imports System.Diagnostics.Eventing.Reader

Public Class Form1
    Dim prix As Integer
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Lestboisson.Items.Add("cafe")
        Lestboisson.Items.Add("jus orange")
        Lestboisson.Items.Add("eau minirale")
        Lestboisson.Items.Add("citronade")


    End Sub

    Private Sub Btncommander_Click(sender As Object, e As EventArgs) Handles Btncommander.Click
        Dim commande As String
        If Rdpizza.Checked Then
            commande = "pizza"
            prix = 10
        ElseIf Rdburger.Checked Then
            commande = "burger"
            prix = 8
        Else
            commande = "pates"
            prix = 15
        End If
        For Each ctrl In grsupplement.Controls
            If ctrl.Checked Then
                commande = commande + " " + ctrl.text
                If ctrl.text = "fromage" Then
                    prix = prix + 2
                ElseIf ctrl.text = "dessert" Then
                    prix = prix + 4
                ElseIf ctrl.text = "frites" Then
                    prix += 2
                End If
            End If
        Next

        commande = commande & "" & Lestboisson.SelectedItem
            prix = prix + 10



        Labafficher.Text = commande & "toatle :" & prix



    End Sub
End Class
