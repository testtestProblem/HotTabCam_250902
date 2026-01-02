//*********************************************************
//
// Copyright (c) Microsoft. All rights reserved.
// This code is licensed under the MIT License (MIT).
// THIS CODE IS PROVIDED *AS IS* WITHOUT WARRANTY OF
// ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING ANY
// IMPLIED WARRANTIES OF FITNESS FOR A PARTICULAR
// PURPOSE, MERCHANTABILITY, OR NON-INFRINGEMENT.
//
//*********************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace CameraManualControls
{
    public sealed partial class MainPage : Page
    {

        private void UpdateExposureControlCapabilities()
        {/*
            var exposureControl = _previewer.MediaCapture.VideoDeviceController.ExposureControl;

            if (exposureControl.Supported)
            {
                ShutterButton.Tag = Visibility.Visible;

                ShutterAutoCheckBox.IsChecked = exposureControl.Auto;

                // Unhook the event handler, so that changing properties on the slider won't trigger an API call
                ShutterSlider.ValueChanged -= ShutterSlider_ValueChanged;

                ShutterSlider.Minimum = exposureControl.Min.Ticks;
                ShutterSlider.Maximum = exposureControl.Max.Ticks;
                ShutterSlider.StepFrequency = exposureControl.Step.Ticks;

                var value = exposureControl.Value;
                ShutterTextBlock.Text = value.TotalMilliseconds + " ms";
                ShutterSlider.Value = value.Ticks;

                ShutterSlider.ValueChanged += ShutterSlider_ValueChanged;
            }
            else
            {
                ShutterButton.Visibility = Visibility.Collapsed;
                ShutterButton.Tag = Visibility.Collapsed;
            }*/
            

            //ShutterAutoCheckBox.IsChecked = exposureControl.Auto;

            // Unhook the event handler, so that changing properties on the slider won't trigger an API call
            ShutterSlider.ValueChanged -= ShutterSlider_ValueChanged;

            ShutterSlider.Minimum = -100;
            ShutterSlider.Maximum = 100;
            ShutterSlider.StepFrequency = 1;

            var value = 0;
            ShutterTextBlock.Text = value.ToString();
            ShutterSlider.Value = value;
            
            ShutterSlider.ValueChanged += ShutterSlider_ValueChanged;

            ShutterAutoCheckBox.Visibility = Visibility.Collapsed;
            ShutterButton.Visibility = Visibility.Collapsed;
            ShutterButton.Tag = Visibility.Collapsed;
        }

        private  void ShutterSlider_ValueChanged(object sender, Windows.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (_settingUpUi) return;

            // var value = TimeSpan.FromTicks((long)(sender as Slider).Value);

            //ShutterTextBlock.Text = value.TotalMilliseconds + " ms";

            // await _previewer.MediaCapture.VideoDeviceController.ExposureControl.SetValueAsync(value);

            var value = (sender as Slider).Value;
            //ShutterTextBlock.Text = value.TotalMilliseconds + " ms";
            _previewer.MediaCapture.VideoDeviceController.Brightness.TrySetValue(value);
        }

        private async void ShutterCheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            var autoShutter = ((sender as CheckBox).IsChecked == true);

            await _previewer.MediaCapture.VideoDeviceController.ExposureControl.SetAutoAsync(autoShutter);
        }

    }
}
