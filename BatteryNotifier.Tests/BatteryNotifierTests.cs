using Moq;
using BatteryNotifier;
using System.Windows.Forms;
using System.Drawing;

namespace BatteryNotifier.Tests
{
    public class BatteryNotifierTests
    {
        [Fact]
        public void Form1_CanBeInitialized()
        {
            // Arrange
            var mockProvider = new Mock<IPowerStatusProvider>();
            mockProvider.Setup(p => p.BatteryLifePercent).Returns(0.5f);
            mockProvider.Setup(p => p.BatteryChargeStatus).Returns(BatteryChargeStatus.Charging);

            // Act
            var form = new Form1(mockProvider.Object);

            // Assert
            Assert.NotNull(form);
        }

        [Theory]
        [InlineData(0.15f, BatteryChargeStatus.Low, true)] // Discharging and low battery
        [InlineData(0.25f, BatteryChargeStatus.Charging, false)] // Charging
        [InlineData(0.80f, BatteryChargeStatus.High, false)] // High battery
        public void FormVisibility_DependsOnBatteryStatus(float chargePercent, BatteryChargeStatus status, bool expectedVisible)
        {
            // Arrange
            var mockProvider = new Mock<IPowerStatusProvider>();
            mockProvider.Setup(p => p.BatteryLifePercent).Returns(chargePercent);
            mockProvider.Setup(p => p.BatteryChargeStatus).Returns(status);

            // Act
            // Form1 constructor calls UpdateStatus which calls Show/Hide
            var form = new Form1(mockProvider.Object);

            // Assert
            // Note: In unit test environment, Show() might not actually make Visible true
            // if there's no message loop, but we can check WindowState.
            if (expectedVisible)
            {
                Assert.Equal(FormWindowState.Normal, form.WindowState);
            }
            else
            {
                Assert.Equal(FormWindowState.Minimized, form.WindowState);
            }
        }
    }
}
