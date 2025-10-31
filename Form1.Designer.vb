<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnSinister = New Button()
        btnMedium = New Button()
        btnDexter = New Button()
        btnExit = New Button()
        lblTranslation = New Label()
        SuspendLayout()
        ' 
        ' btnSinister
        ' 
        btnSinister.Location = New Point(197, 213)
        btnSinister.Name = "btnSinister"
        btnSinister.Size = New Size(159, 29)
        btnSinister.TabIndex = 0
        btnSinister.Text = "Sinister"
        btnSinister.UseVisualStyleBackColor = True
        ' 
        ' btnMedium
        ' 
        btnMedium.Location = New Point(367, 213)
        btnMedium.Name = "btnMedium"
        btnMedium.Size = New Size(159, 29)
        btnMedium.TabIndex = 1
        btnMedium.Text = "Medium"
        btnMedium.UseVisualStyleBackColor = True
        ' 
        ' btnDexter
        ' 
        btnDexter.Location = New Point(541, 213)
        btnDexter.Name = "btnDexter"
        btnDexter.Size = New Size(159, 29)
        btnDexter.TabIndex = 2
        btnDexter.Text = "Dexter"
        btnDexter.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(345, 318)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(159, 29)
        btnExit.TabIndex = 3
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblTranslation
        ' 
        lblTranslation.AutoSize = True
        lblTranslation.Location = New Point(367, 102)
        lblTranslation.Name = "lblTranslation"
        lblTranslation.Size = New Size(0, 20)
        lblTranslation.TabIndex = 4
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(936, 462)
        Controls.Add(btnSinister)
        Controls.Add(lblTranslation)
        Controls.Add(btnExit)
        Controls.Add(btnDexter)
        Controls.Add(btnMedium)
        Name = "Form1"
        Text = "Latin Translator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnSinister As Button
    Friend WithEvents btnMedium As Button
    Friend WithEvents btnDexter As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblTranslation As Label

End Class
