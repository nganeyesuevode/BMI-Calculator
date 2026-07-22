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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label1 = New Label()
        Label2 = New Label()
        txtWeight = New TextBox()
        Label3 = New Label()
        btnCalculate = New Button()
        txtHeight = New TextBox()
        lblBMI = New Label()
        lblCategory = New Label()
        lblCategoryResult = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Lucida Console", 13.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.HotTrack
        Label1.Location = New Point(208, 164)
        Label1.Name = "Label1"
        Label1.Size = New Size(505, 23)
        Label1.TabIndex = 0
        Label1.Text = "BMI Calculator developed by Evode"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Elephant", 16.1999989F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(302, 224)
        Label2.Name = "Label2"
        Label2.Size = New Size(180, 35)
        Label2.TabIndex = 1
        Label2.Text = "Weight(Kg)"
        ' 
        ' txtWeight
        ' 
        txtWeight.Location = New Point(513, 224)
        txtWeight.Name = "txtWeight"
        txtWeight.Size = New Size(125, 27)
        txtWeight.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Elephant", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(312, 284)
        Label3.Name = "Label3"
        Label3.Size = New Size(170, 35)
        Label3.TabIndex = 3
        Label3.Text = "Height(m)"
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Font = New Font("Elephant", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCalculate.Location = New Point(120, 460)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(307, 84)
        btnCalculate.TabIndex = 4
        btnCalculate.Text = "Calculate BMI"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' txtHeight
        ' 
        txtHeight.Location = New Point(513, 284)
        txtHeight.Name = "txtHeight"
        txtHeight.Size = New Size(125, 27)
        txtHeight.TabIndex = 5
        ' 
        ' lblBMI
        ' 
        lblBMI.AutoSize = True
        lblBMI.BackColor = Color.Transparent
        lblBMI.Font = New Font("Elephant", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBMI.Location = New Point(147, 572)
        lblBMI.Name = "lblBMI"
        lblBMI.Size = New Size(120, 35)
        lblBMI.TabIndex = 6
        lblBMI.Text = "BMI: --"
        ' 
        ' lblCategory
        ' 
        lblCategory.AutoSize = True
        lblCategory.Location = New Point(147, 645)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(0, 20)
        lblCategory.TabIndex = 7
        ' 
        ' lblCategoryResult
        ' 
        lblCategoryResult.AutoSize = True
        lblCategoryResult.Font = New Font("Elephant", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCategoryResult.Location = New Point(21, 645)
        lblCategoryResult.Name = "lblCategoryResult"
        lblCategoryResult.Size = New Size(178, 35)
        lblCategoryResult.TabIndex = 8
        lblCategoryResult.Text = "Category: --"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Zoom
        ClientSize = New Size(975, 746)
        Controls.Add(lblCategoryResult)
        Controls.Add(lblCategory)
        Controls.Add(lblBMI)
        Controls.Add(txtHeight)
        Controls.Add(btnCalculate)
        Controls.Add(Label3)
        Controls.Add(txtWeight)
        Controls.Add(Label2)
        Controls.Add(Label1)
        DoubleBuffered = True
        Name = "Form1"
        Text = "Evode"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtWeight As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents txtHeight As TextBox
    Friend WithEvents lblBMI As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents lblCategoryResult As Label

End Class
