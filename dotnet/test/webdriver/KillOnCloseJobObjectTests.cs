// <copyright file="KillOnCloseJobObjectTests.cs" company="Selenium Committers">
// Licensed to the Software Freedom Conservancy (SFC) under one
// or more contributor license agreements.  See the NOTICE file
// distributed with this work for additional information
// regarding copyright ownership.  The SFC licenses this file
// to you under the Apache License, Version 2.0 (the
// "License"); you may not use this file except in compliance
// with the License.  You may obtain a copy of the License at
//
//   http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing,
// software distributed under the License is distributed on an
// "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
// KIND, either express or implied.  See the License for the
// specific language governing permissions and limitations
// under the License.
// </copyright>

using System.Diagnostics;
using OpenQA.Selenium.Internal;

namespace OpenQA.Selenium.Tests;

[TestFixture]
public class KillOnCloseJobObjectTests
{
    [Test]
    [Platform("Win")]
    public void ProcessAddedToJobObjectIsTerminatedWhenJobObjectIsDisposed()
    {
        ProcessStartInfo startInfo = new("ping", "-n 30 127.0.0.1")
        {
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using Process process = Process.Start(startInfo)!;

        try
        {
            using (KillOnCloseJobObject jobObject = new())
            {
                jobObject.AddProcess(process);
            }

            // Disposing the job object closes the last job handle, and the operating
            // system must terminate every process still associated with the job.
            bool exitedWithinTimeout = false;
            try
            {
                exitedWithinTimeout = process.WaitForExit(5000);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // WaitForExit can throw if the process handle is already invalid.
                exitedWithinTimeout = true;
            }

            Assert.That(exitedWithinTimeout, Is.True, "The process added to the job object should be terminated when the job object is disposed");
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill();
            }
        }
    }
}
