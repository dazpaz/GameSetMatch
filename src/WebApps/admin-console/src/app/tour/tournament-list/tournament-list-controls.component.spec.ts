import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { TournamentListControlsComponent } from './tournament-list-controls.component';
import { Surface, TournamentLevel } from './tournament';
import { EventKey } from './tournament-list.types';

describe('TournamentListControlsComponent', () => {
    let component: TournamentListControlsComponent;
    let fixture: ComponentFixture<TournamentListControlsComponent>;

    const setDefaultInputs = () => {
      fixture.componentRef.setInput('searchTerm', 'Open');
      fixture.componentRef.setInput('showInactive', false);
      fixture.componentRef.setInput('filterEnabled', false);
      fixture.componentRef.setInput('levelFilter', '');
      fixture.componentRef.setInput('surfaceFilter', '');
      fixture.componentRef.setInput('selectedEvents', new Set<EventKey>());
      fixture.componentRef.setInput('levelOptions', [TournamentLevel.GsmSlam, TournamentLevel.Gsm500]);
      fixture.componentRef.setInput('surfaceOptions', [Surface.Clay, Surface.Hard]);
    };

    beforeEach(async () => {
      await TestBed.configureTestingModule({
        imports: [TournamentListControlsComponent],
        providers: [provideRouter([])],
      }).compileComponents();

      fixture = TestBed.createComponent(TournamentListControlsComponent);
      component = fixture.componentInstance;
      setDefaultInputs();
      fixture.detectChanges();
    });

    it('should create the component', () => {
      expect(component).toBeTruthy();
    });

    it('should render the create link and input-controlled search and inactive state', () => {
      const element = fixture.nativeElement as HTMLElement;

      const createLink = element.querySelector<HTMLAnchorElement>('a.btn-primary')!;
      const search = element.querySelector<HTMLInputElement>('#searchTerm')!;
      const showInactive = element.querySelector<HTMLInputElement>('#showInactive')!;

      expect(createLink.textContent?.trim()).toBe('Create');
      expect(createLink.getAttribute('href')).toBe('/tour/create-tournament');
      expect(search.value).toBe('Open');
      expect(showInactive.checked).toBe(false);
      expect(element.querySelector('#filterControls')).toBeNull();
    });

    it('should show filter selections and reflect their inputs when filtering is enabled', () => {
      fixture.componentRef.setInput('filterEnabled', true);
      fixture.componentRef.setInput('levelFilter', `${TournamentLevel.Gsm500}`);
      fixture.componentRef.setInput('surfaceFilter', `${Surface.Clay}`);
      fixture.componentRef.setInput('selectedEvents', new Set<EventKey>(['mensSingles']));
      fixture.detectChanges();

      const element = fixture.nativeElement as HTMLElement;
      const filterButton = element.querySelector<HTMLButtonElement>('#filterToggle')!;
      const levelFilter = element.querySelector<HTMLSelectElement>('#levelFilter')!;
      const surfaceFilter = element.querySelector<HTMLSelectElement>('#surfaceFilter')!;
      const mensSingles = element.querySelector<HTMLInputElement>('#event-mensSingles')!;

      expect(filterButton.classList.contains('active')).toBe(true);
      expect(filterButton.getAttribute('aria-pressed')).toBe('true');
      expect(levelFilter.value).toBe(`${TournamentLevel.Gsm500}`);
      expect(Array.from(levelFilter.options, (option) => option.text)).toEqual([
        'All',
        'Grand Slam',
        'GSM 500',
      ]);
      expect(surfaceFilter.value).toBe(`${Surface.Clay}`);
      expect(Array.from(surfaceFilter.options, (option) => option.text)).toEqual([
        'All',
        'Clay',
        'Hard',
      ]);
      expect(mensSingles.checked).toBe(true);
      expect(element.querySelectorAll('#filterControls input[type="checkbox"]').length).toBe(5);
    });

    it('should emit outputs for search, filter, and inactive controls', () => {
      const element = fixture.nativeElement as HTMLElement;
      const searchTerms: string[] = [];
      let searchRequested = 0;
      let filterToggled = 0;
      const inactiveChanges: boolean[] = [];

      component.searchTermChange.subscribe((value) => searchTerms.push(value));
      component.searchRequested.subscribe(() => searchRequested++);
      component.filterToggle.subscribe(() => filterToggled++);
      component.showInactiveChange.subscribe((value) => inactiveChanges.push(value));

      const search = element.querySelector<HTMLInputElement>('#searchTerm')!;
      search.value = 'Doubles';
      search.dispatchEvent(new Event('input'));
      search.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter' }));
      search.dispatchEvent(new Event('search'));
      element.querySelector<HTMLButtonElement>('#filterToggle')!.click();
      const showInactive = element.querySelector<HTMLInputElement>('#showInactive')!;
      showInactive.checked = true;
      showInactive.dispatchEvent(new Event('change'));

      expect(searchTerms).toEqual(['Doubles']);
      expect(searchRequested).toBe(2);
      expect(filterToggled).toBe(1);
      expect(inactiveChanges).toEqual([true]);
    });

    it('should emit selected values from level, surface, and event controls', () => {
      fixture.componentRef.setInput('filterEnabled', true);
      fixture.detectChanges();

      const levelChanges: string[] = [];
      const surfaceChanges: string[] = [];
      const eventChanges: { key: EventKey; selected: boolean }[] = [];
      component.levelFilterChange.subscribe((value) => levelChanges.push(value));
      component.surfaceFilterChange.subscribe((value) => surfaceChanges.push(value));
      component.eventToggle.subscribe((value) => eventChanges.push(value));

      const element = fixture.nativeElement as HTMLElement;
      const levelFilter = element.querySelector<HTMLSelectElement>('#levelFilter')!;
      levelFilter.value = `${TournamentLevel.GsmSlam}`;
      levelFilter.dispatchEvent(new Event('change'));

      const surfaceFilter = element.querySelector<HTMLSelectElement>('#surfaceFilter')!;
      surfaceFilter.value = `${Surface.Hard}`;
      surfaceFilter.dispatchEvent(new Event('change'));

      const mixedDoubles = element.querySelector<HTMLInputElement>('#event-mixedDoubles')!;
      mixedDoubles.checked = true;
      mixedDoubles.dispatchEvent(new Event('change'));

      expect(levelChanges).toEqual([`${TournamentLevel.GsmSlam}`]);
      expect(surfaceChanges).toEqual([`${Surface.Hard}`]);
      expect(eventChanges).toEqual([{ key: 'mixedDoubles', selected: true }]);
    });
});