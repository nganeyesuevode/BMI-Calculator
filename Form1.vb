Public Class Form1

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim weight As Double
        Dim height As Double
        Dim bmi As Double

        ' Check if user entered valid numbers
        If Double.TryParse(txtWeight.Text, weight) AndAlso Double.TryParse(txtHeight.Text, height) Then
            If height > 0 Then
                ' Calculate BMI: weight / (height * height)
                bmi = weight / (height * height)

                ' Display BMI rounded to 2 decimal places
                lblBMI.Text = "BMI: " & bmi.ToString("F2")

                ' Determine Health Category and set text colors
                If bmi < 18.5 Then
                    lblCategoryResult.Text = "Category: Underweight"
                    lblCategoryResult.ForeColor = Color.Blue
                ElseIf bmi >= 18.5 And bmi < 25 Then
                    lblCategoryResult.Text = "Category: Normal weight"
                    lblCategoryResult.ForeColor = Color.Green
                ElseIf bmi >= 25 And bmi < 30 Then
                    lblCategoryResult.Text = "Category: Overweight"
                    lblCategoryResult.ForeColor = Color.Orange
                Else
                    lblCategoryResult.Text = "Category: Obese"
                    lblCategoryResult.ForeColor = Color.Red
                End If
            Else
                MessageBox.Show("Height must be greater than 0.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Else
            MessageBox.Show("Please enter valid numbers for weight and height.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

End Class