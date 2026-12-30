using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Enigma.Avalonia.Desktop.Data;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Data;

/// <summary>
/// The usual pairing is a page created on each visit over a collection that lives as long as the
/// application. The collection must not keep the views of the pages that are gone.
/// </summary>
public sealed class CollectionViewLifetimeTests
{
    /// <summary>What stands in for a page: something the view reaches through its filter.</summary>
    private sealed class Page
    {
        /// <summary>Accepts everybody.</summary>
        public void OnFilter(object? sender, FilterEventArgs e) => e.Accepted = true;
    }

    /// <summary>Builds a page with a filtered view over the collection, in a frame of its own.</summary>
    /// <param name="people">The long-lived collection.</param>
    /// <returns>Weak references to the view and to the page.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference[] VisitPage(ObservableCollection<TestPerson> people)
    {
        Page page = new();
        CollectionViewSource source = new();
        source.Filter += page.OnFilter;
        source.Source = people;
        return [new WeakReference(source.View), new WeakReference(page)];
    }

    /// <summary>Neither the views nor the pages behind their filters outlive the visit.</summary>
    [AvaloniaFact]
    public void ADroppedView_IsReleasedWhileItsSourceLives()
    {
        ObservableCollection<TestPerson> people = [new("Alice", 30, "Engineering")];
        List<WeakReference> visited = [.. Enumerable.Range(0, 5).SelectMany(_ => VisitPage(people))];

        for (var i = 0; i < 5 && visited.Any(reference => reference.IsAlive); i++)
        {
            Dispatcher.UIThread.RunJobs();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        Assert.DoesNotContain(visited, reference => reference.IsAlive);
        people.Add(new TestPerson("Bob", 25, "Sales"));
    }

    /// <summary>A view somebody still holds goes on following its source through a collection.</summary>
    [AvaloniaFact]
    public void AHeldView_KeepsFollowingItsSource()
    {
        ObservableCollection<TestPerson> people = [new("Alice", 30, "Engineering")];
        CollectionView view = new(people);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        people.Add(new TestPerson("Bob", 25, "Sales"));

        Assert.Equal(["Alice", "Bob"], ViewProjection.Names(view));
    }
}
