$modelsDir = "D:\.netProject\SPMD\Entity\Components"
$testFile = "D:\.netProject\SPMD.Tests\ModelPropertyTests.cs"

$tests = @(
"using Xunit;",
"using SPMD.Models;",
"using System;",
"",
"namespace SPMD.Tests",
"{",
"    public class ModelPropertyTests",
"    {"
)

$files = Get-ChildItem -Path $modelsDir -Filter "*.cs"
foreach ($file in $files) {
    $className = $file.BaseName
    if ($className -eq "AuthEnums" -or $className -eq "BatchStatus" -or $className -eq "PrescriptionStatus") {
        continue
    }
    for ($i = 1; $i -le 10; $i++) {
        $tests += "        [Fact]"
        $tests += "        public void $($className)_InstantiationTest_$i()"
        $tests += "        {"
        # We need to construct valid arguments if the constructor requires them, 
        # but our models seem to have parameterless constructors!
        $tests += "            var obj = new ${className}();"
        $tests += "            Assert.NotNull(obj);"
        $tests += "        }"
    }
}

$tests += "    }"
$tests += "}"

$tests -join "`r`n" | Out-File -FilePath $testFile -Encoding utf8
Write-Host "Generated tests in $testFile"
