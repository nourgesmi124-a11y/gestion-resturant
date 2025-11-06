<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Btnanuler = New System.Windows.Forms.Button()
        Me.Btncommander = New System.Windows.Forms.Button()
        Me.grsupplement = New System.Windows.Forms.GroupBox()
        Me.Chlfromage = New System.Windows.Forms.CheckBox()
        Me.Chkfrites = New System.Windows.Forms.CheckBox()
        Me.Chkdessert = New System.Windows.Forms.CheckBox()
        Me.grplats = New System.Windows.Forms.GroupBox()
        Me.Rdpates = New System.Windows.Forms.RadioButton()
        Me.Rdburger = New System.Windows.Forms.RadioButton()
        Me.Rdpizza = New System.Windows.Forms.RadioButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Lestboisson = New System.Windows.Forms.ListBox()
        Me.Labafficher = New System.Windows.Forms.Label()
        Me.grsupplement.SuspendLayout()
        Me.grplats.SuspendLayout()
        Me.SuspendLayout()
        '
        'Btnanuler
        '
        Me.Btnanuler.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Btnanuler.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btnanuler.Location = New System.Drawing.Point(341, 563)
        Me.Btnanuler.Name = "Btnanuler"
        Me.Btnanuler.Size = New System.Drawing.Size(180, 55)
        Me.Btnanuler.TabIndex = 7
        Me.Btnanuler.Text = "anuuler"
        Me.Btnanuler.UseVisualStyleBackColor = False
        '
        'Btncommander
        '
        Me.Btncommander.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Btncommander.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btncommander.Location = New System.Drawing.Point(68, 563)
        Me.Btncommander.Name = "Btncommander"
        Me.Btncommander.Size = New System.Drawing.Size(211, 55)
        Me.Btncommander.TabIndex = 6
        Me.Btncommander.Text = "commander"
        Me.Btncommander.UseVisualStyleBackColor = False
        '
        'grsupplement
        '
        Me.grsupplement.BackColor = System.Drawing.SystemColors.ControlDark
        Me.grsupplement.Controls.Add(Me.Chlfromage)
        Me.grsupplement.Controls.Add(Me.Chkfrites)
        Me.grsupplement.Controls.Add(Me.Chkdessert)
        Me.grsupplement.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grsupplement.Location = New System.Drawing.Point(27, 293)
        Me.grsupplement.Name = "grsupplement"
        Me.grsupplement.Size = New System.Drawing.Size(372, 228)
        Me.grsupplement.TabIndex = 5
        Me.grsupplement.TabStop = False
        Me.grsupplement.Text = "supplement"
        '
        'Chlfromage
        '
        Me.Chlfromage.AutoSize = True
        Me.Chlfromage.Location = New System.Drawing.Point(38, 161)
        Me.Chlfromage.Name = "Chlfromage"
        Me.Chlfromage.Size = New System.Drawing.Size(131, 33)
        Me.Chlfromage.TabIndex = 2
        Me.Chlfromage.Text = "fromage"
        Me.Chlfromage.UseVisualStyleBackColor = True
        '
        'Chkfrites
        '
        Me.Chkfrites.AutoSize = True
        Me.Chkfrites.Location = New System.Drawing.Point(38, 101)
        Me.Chkfrites.Name = "Chkfrites"
        Me.Chkfrites.Size = New System.Drawing.Size(93, 33)
        Me.Chkfrites.TabIndex = 1
        Me.Chkfrites.Text = "frites"
        Me.Chkfrites.UseVisualStyleBackColor = True
        '
        'Chkdessert
        '
        Me.Chkdessert.AutoSize = True
        Me.Chkdessert.Location = New System.Drawing.Point(38, 52)
        Me.Chkdessert.Name = "Chkdessert"
        Me.Chkdessert.Size = New System.Drawing.Size(122, 33)
        Me.Chkdessert.TabIndex = 0
        Me.Chkdessert.Text = "dessert"
        Me.Chkdessert.UseVisualStyleBackColor = True
        '
        'grplats
        '
        Me.grplats.BackColor = System.Drawing.Color.Silver
        Me.grplats.Controls.Add(Me.Rdpates)
        Me.grplats.Controls.Add(Me.Rdburger)
        Me.grplats.Controls.Add(Me.Rdpizza)
        Me.grplats.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grplats.Location = New System.Drawing.Point(21, 23)
        Me.grplats.Name = "grplats"
        Me.grplats.Size = New System.Drawing.Size(371, 220)
        Me.grplats.TabIndex = 4
        Me.grplats.TabStop = False
        Me.grplats.Text = "chix de plat"
        '
        'Rdpates
        '
        Me.Rdpates.AutoSize = True
        Me.Rdpates.Location = New System.Drawing.Point(9, 147)
        Me.Rdpates.Name = "Rdpates"
        Me.Rdpates.Size = New System.Drawing.Size(98, 33)
        Me.Rdpates.TabIndex = 2
        Me.Rdpates.TabStop = True
        Me.Rdpates.Text = "pates"
        Me.Rdpates.UseVisualStyleBackColor = True
        '
        'Rdburger
        '
        Me.Rdburger.AutoSize = True
        Me.Rdburger.Location = New System.Drawing.Point(9, 90)
        Me.Rdburger.Name = "Rdburger"
        Me.Rdburger.Size = New System.Drawing.Size(111, 33)
        Me.Rdburger.TabIndex = 1
        Me.Rdburger.TabStop = True
        Me.Rdburger.Text = "burger"
        Me.Rdburger.UseVisualStyleBackColor = True
        '
        'Rdpizza
        '
        Me.Rdpizza.AutoSize = True
        Me.Rdpizza.Location = New System.Drawing.Point(9, 35)
        Me.Rdpizza.Name = "Rdpizza"
        Me.Rdpizza.Size = New System.Drawing.Size(94, 33)
        Me.Rdpizza.TabIndex = 0
        Me.Rdpizza.TabStop = True
        Me.Rdpizza.Text = "pizza"
        Me.Rdpizza.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Red
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(462, 38)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 29)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "boisson"
        '
        'Lestboisson
        '
        Me.Lestboisson.BackColor = System.Drawing.Color.Gray
        Me.Lestboisson.FormattingEnabled = True
        Me.Lestboisson.ItemHeight = 16
        Me.Lestboisson.Location = New System.Drawing.Point(603, 38)
        Me.Lestboisson.Name = "Lestboisson"
        Me.Lestboisson.Size = New System.Drawing.Size(260, 116)
        Me.Lestboisson.TabIndex = 9
        '
        'Labafficher
        '
        Me.Labafficher.AutoSize = True
        Me.Labafficher.BackColor = System.Drawing.Color.Red
        Me.Labafficher.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labafficher.Location = New System.Drawing.Point(628, 447)
        Me.Labafficher.Name = "Labafficher"
        Me.Labafficher.Size = New System.Drawing.Size(101, 32)
        Me.Labafficher.TabIndex = 10
        Me.Labafficher.Text = "facture"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1051, 658)
        Me.Controls.Add(Me.Labafficher)
        Me.Controls.Add(Me.Lestboisson)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Btnanuler)
        Me.Controls.Add(Me.Btncommander)
        Me.Controls.Add(Me.grsupplement)
        Me.Controls.Add(Me.grplats)
        Me.Name = "Form1"
        Me.Text = "commande"
        Me.grsupplement.ResumeLayout(False)
        Me.grsupplement.PerformLayout()
        Me.grplats.ResumeLayout(False)
        Me.grplats.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Btnanuler As Button
    Friend WithEvents Btncommander As Button
    Friend WithEvents grsupplement As GroupBox
    Friend WithEvents grplats As GroupBox
    Friend WithEvents Rdpizza As RadioButton
    Friend WithEvents Rdpates As RadioButton
    Friend WithEvents Rdburger As RadioButton
    Friend WithEvents Chkdessert As CheckBox
    Friend WithEvents Chlfromage As CheckBox
    Friend WithEvents Chkfrites As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Lestboisson As ListBox
    Friend WithEvents Labafficher As Label
End Class
