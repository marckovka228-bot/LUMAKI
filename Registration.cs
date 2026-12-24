// SPDX-FileCopyrightText: 2026 LUMAKI contributors
// SPDX-License-Identifier: GPL-3.0-only
using System;
using Microsoft.Win32;
// This edition never registers a URL protocol/default browser or changes primary registration.
static class Registration{
 public static bool Own(RegistryKey user,string exe){return false;}
 public static void Add(RegistryKey user,string exe){throw new InvalidOperationException("LUMAKI Open Source Preview cannot register as default browser.");}
 public static void Remove(RegistryKey user,string exe){}
}