Imports System.Collections
Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtNom.Clear()
        txtEmail.Clear()
        txtTel.Clear()
        cboNationnalite.SelectedIndex = -1
        chkHomme.Checked = False
        chkFemme.Checked = False
        txtNom.Focus()
    End Sub

    Dim listePersonnes As New ArrayList()

        Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Ajouter les pays dans le ComboBox
        cboNationnalite.Items.AddRange({"Cameroun", "France", "Canada", "Sénégal", "Côte d'Ivoire"})

        ' Configurer le DataGridView
        With DataGridView1
                .Columns.Add("Nom", "Nom")
                .Columns.Add("Email", "Email")
            .Columns.Add("Nationalite", "Nationalité")
            .Columns.Add("Tel", "Téléphone")
            .Columns.Add("Sexe", "Sexe")


            ' Colonnes boutons
            Dim btnModifier As New DataGridViewButtonColumn()
                btnModifier.HeaderText = "Action"
                btnModifier.Text = "Modifier"
                btnModifier.UseColumnTextForButtonValue = True
                .Columns.Add(btnModifier)

                Dim btnSupprimer As New DataGridViewButtonColumn()
                btnSupprimer.HeaderText = ""
                btnSupprimer.Text = "Supprimer"
                btnSupprimer.UseColumnTextForButtonValue = True
                .Columns.Add(btnSupprimer)
            End With
        End Sub

    ' Bouton Ajouter
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim nom As String = txtNom.Text
        Dim email As String = txtEmail.Text
        Dim tel As String = txtTel.Text
        Dim nat As String = cboNationnalite.Text
        Dim sexe As String = ""

        ' Vérifier le sexe
        If chkHomme.Checked And chkFemme.Checked Then
            MessageBox.Show("Veuillez choisir un seul sexe !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        ElseIf chkHomme.Checked Then
            sexe = "Homme"
        ElseIf chkFemme.Checked Then
            sexe = "Femme"
        Else
            MessageBox.Show("Veuillez choisir le sexe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Créer une personne et l’ajouter dans l’ArrayList
        Dim p As New Utilisateur(nom, email, sexe, tel, nat)
        listePersonnes.Add(p)

        ' Ajouter dans le DataGridView
        DataGridView1.Rows.Add(p.Nom, p.Email, p.Sexe, p.Telephone, p.Nationnalite)

        ' Réinitialiser les champs
        txtNom.Clear()
        txtEmail.Clear()
        txtTel.Clear()
        cboNationnalite.SelectedIndex = -1
        chkHomme.Checked = False
        chkFemme.Checked = False
        txtNom.Focus()
    End Sub
    ' Éviter l’erreur quand on clique ailleurs
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        ' Protection: colonne en-tête ou ligne hors zone
        If e.RowIndex < 0 Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub

        ' Évite la ligne "nouvelle ligne" si AllowUserToAddRows = True
        If DataGridView1.Rows(e.RowIndex).IsNewRow Then Exit Sub

        Dim col As DataGridViewColumn = DataGridView1.Columns(e.ColumnIndex)

        ' Vérifier si on a cliqué sur une colonne bouton
        If TypeOf col Is DataGridViewButtonColumn Then
            Select Case col.Name
                Case "btnSupprimer"
                    If MessageBox.Show("Voulez-vous supprimer cette ligne ?", "Confirmer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        ' Supprimer de l'ArrayList si présent
                        If listePersonnes IsNot Nothing AndAlso listePersonnes.Count > e.RowIndex Then
                            listePersonnes.RemoveAt(e.RowIndex)
                        End If
                        ' Supprimer la ligne du DGV
                        DataGridView1.Rows.RemoveAt(e.RowIndex)
                    End If

                Case "btnModifier"
                    ' Charger les valeurs dans les champs pour modification
                    Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
                    txtNom.Text = row.Cells("Nom").Value?.ToString()
                    txtEmail.Text = row.Cells("Email").Value?.ToString()
                    cboNationnalite.Text = row.Cells("Nationalite").Value?.ToString()
                    txtTel.Text = row.Cells("Tel").Value?.ToString()
                    Dim sexeVal As String = row.Cells("Sexe").Value?.ToString()
                    chkHomme.Checked = (sexeVal = "Homme")
                    chkFemme.Checked = (sexeVal = "Femme")

                    ' On supprime la ligne actuelle pour la réenregistrer après modification
                    If listePersonnes IsNot Nothing AndAlso listePersonnes.Count > e.RowIndex Then
                        listePersonnes.RemoveAt(e.RowIndex)
                    End If
                    DataGridView1.Rows.RemoveAt(e.RowIndex)

            End Select
        End If
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class