Public Class Utilisateur
    Public Property Nom As String
    Public Property Email As String
    Public Property Nationnalite As String
    Public Property Telephone As String
    Public Property Sexe As String

    Public Sub New(nom As String, email As String, nationalite As String, telephone As String, sexe As String)
        Me.Nom = nom
        Me.Email = email
        Me.Nationnalite = nationalite
        Me.Telephone = telephone
        Me.Sexe = sexe

    End Sub
End Class
