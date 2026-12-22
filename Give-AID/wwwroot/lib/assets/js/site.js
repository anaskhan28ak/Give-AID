/* Give-AID Shared Interactive Scripts (Public, Donor & Admin) */
(function () {
  'use strict';

  function qs(selector, root) {
    return (root || document).querySelector(selector);
  }

  function qsa(selector, root) {
    return Array.prototype.slice.call((root || document).querySelectorAll(selector));
  }

  function formatRs(num) {
    var n = parseInt(String(num).replace(/[^0-9]/g, ''), 10);
    if (!n || n <= 0) n = 2500;
    return 'Rs ' + n.toLocaleString('en-PK');
  }

  /* 1. Drawers (Public Mobile Nav + Admin Mobile Nav) */
  function initDrawers() {
    function bindDrawer(openSelector, drawerId, closeSelector, backdropSelector) {
      var drawer = document.getElementById(drawerId);
      if (!drawer) return;

      function openDrawer() {
        drawer.classList.remove('hidden');
        drawer.classList.add('flex');
        document.body.classList.add('modal-open');
      }

      function closeDrawer() {
        drawer.classList.add('hidden');
        drawer.classList.remove('flex');
        document.body.classList.remove('modal-open');
      }

      qsa(openSelector).forEach(function (btn) {
        btn.addEventListener('click', openDrawer);
      });

      qsa(closeSelector, drawer).forEach(function (btn) {
        btn.addEventListener('click', closeDrawer);
      });

      var backdrop = qs(backdropSelector, drawer);
      if (backdrop) {
        backdrop.addEventListener('click', closeDrawer);
      }

      document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape' && !drawer.classList.contains('hidden')) {
          closeDrawer();
        }
      });
    }

    bindDrawer('[data-mobile-menu-open]', 'mobile-nav-drawer', '[data-mobile-menu-close]', '[data-drawer-backdrop]');
    bindDrawer('[data-admin-menu-open]', 'admin-mobile-drawer', '[data-admin-menu-close]', '[data-drawer-backdrop]');
  }

  /* 2. Quick Donate Widget on Home Page */
  function initHomeQuickDonate() {
    var widget = document.getElementById('quick-donate');
    if (!widget) return;

    var selectedCause = 'Zakat';
    var selectedAmount = 2500;

    var causeTabs = qsa('[role="tablist"] [role="tab"]', widget);
    var chipButtons = qsa('[data-component-type="chip"]', widget);
    var customInput = qs('input[type="number"]', widget);
    var continueBtn = qs('[data-quick-donate-submit]', widget);

    causeTabs.forEach(function (tab) {
      tab.addEventListener('click', function () {
        causeTabs.forEach(function (t) {
          t.setAttribute('aria-selected', 'false');
          t.className = 'px-sm py-sm rounded border border-outline-variant bg-surface-container-lowest text-on-surface hover:bg-surface-container-low font-label text-label-sm';
        });
        tab.setAttribute('aria-selected', 'true');
        tab.className = 'px-sm py-sm rounded bg-primary text-on-primary font-label text-label-sm';
        selectedCause = tab.textContent.trim();
      });
    });

    chipButtons.forEach(function (chip) {
      chip.addEventListener('click', function () {
        chipButtons.forEach(function (c) {
          c.setAttribute('aria-pressed', 'false');
          c.className = 'px-md py-sm rounded-full border border-outline-variant bg-surface-container-lowest text-on-surface hover:bg-surface-container-low tabular-nums font-label text-label-lg';
        });
        chip.setAttribute('aria-pressed', 'true');
        chip.className = 'px-md py-sm rounded-full bg-primary text-on-primary tabular-nums font-label text-label-lg';
        selectedAmount = parseInt(chip.textContent.replace(/[^0-9]/g, ''), 10) || 2500;
        if (customInput) customInput.value = '';
      });
    });

    if (customInput) {
      customInput.addEventListener('input', function () {
        var v = parseInt(customInput.value, 10);
        if (v > 0) {
          selectedAmount = v;
          chipButtons.forEach(function (c) {
            c.setAttribute('aria-pressed', 'false');
            c.className = 'px-md py-sm rounded-full border border-outline-variant bg-surface-container-lowest text-on-surface hover:bg-surface-container-low tabular-nums font-label text-label-lg';
          });
        }
      });
    }

    if (continueBtn) {
      continueBtn.addEventListener('click', function () {
        var params = new URLSearchParams();
        params.set('cause', selectedCause);
        params.set('amount', String(selectedAmount));
        params.set('step', '2');
        window.location.href = (window.GA.donate + '?') + params.toString();
      });
    }
  }

  /* 3. Home Search & Active Causes Filter */
  function initHomeFilters() {
    var searchForm = qs('[data-home-ngo-search]');
    if (searchForm) {
      searchForm.addEventListener('submit', function (e) {
        e.preventDefault();
        var input = qs('input[type="search"]', searchForm);
        var q = input ? input.value.trim() : '';
        window.location.href = q ? (window.GA.ngos + '?q=') + encodeURIComponent(q) : window.GA.ngos;
      });
    }

    var filterGroup = qs('[data-home-cause-filters]');
    if (filterGroup) {
      var btns = qsa('button', filterGroup);
      var cards = qsa('[data-cause-card]');
      btns.forEach(function (btn) {
        btn.addEventListener('click', function () {
          btns.forEach(function (b) {
            b.className = 'px-md py-xs rounded-full border border-outline-variant bg-surface-container-lowest text-on-surface font-label text-label-sm';
          });
          btn.className = 'px-md py-xs rounded-full bg-primary text-on-primary font-label text-label-sm';
          var filter = btn.getAttribute('data-cause-filter');
          cards.forEach(function (card) {
            var cat = (card.getAttribute('data-cause-category') || '').toLowerCase();
            if (filter === 'all' || cat.indexOf(filter.toLowerCase()) !== -1) {
              card.classList.remove('hidden');
            } else {
              card.classList.add('hidden');
            }
          });
        });
      });
    }
  }

  /* 4. Donate 3-Step Flow */
  function initDonateFlow() {
    var step1 = document.getElementById('step-panel-1');
    var step2 = document.getElementById('step-panel-2');
    var step3 = document.getElementById('step-panel-3');
    if (!step1 || !step2 || !step3) return;

    var state = {
      step: 1,
      frequency: 'One-time',
      cause: 'Zakat',
      ngo: 'Roshan Taleem Trust',
      amount: 2500,
      paymentMethod: 'Card (Visa, Mastercard)'
    };

    var summaryCat = document.getElementById('summary-category');
    var summaryNgo = document.getElementById('summary-ngo');
    var summaryFreq = document.getElementById('summary-frequency');
    var summaryTotal = document.getElementById('summary-total');
    var payBtnLabel = document.getElementById('complete-donation-label');

    function syncSummary() {
      if (summaryCat) summaryCat.textContent = state.cause;
      if (summaryNgo) summaryNgo.textContent = state.ngo;
      if (summaryFreq) summaryFreq.textContent = state.frequency;
      if (summaryTotal) summaryTotal.textContent = formatRs(state.amount);
      if (payBtnLabel) payBtnLabel.textContent = 'Complete Donation ' + formatRs(state.amount);
    }

    window.setStep = function (step) {
      state.step = step;
      [1, 2, 3].forEach(function (n) {
        var panel = document.getElementById('step-panel-' + n);
        var btn = document.getElementById('step-btn-' + n);
        if (!panel || !btn) return;
        if (n === step) {
          panel.classList.remove('hidden');
          panel.classList.add('flex');
          btn.classList.remove('bg-surface-container', 'text-on-surface-variant');
          btn.classList.add('bg-primary', 'text-on-primary');
        } else {
          panel.classList.add('hidden');
          panel.classList.remove('flex');
          btn.classList.remove('bg-primary', 'text-on-primary');
          btn.classList.add('bg-surface-container', 'text-on-surface-variant');
        }
      });
    };

    // Frequency toggle
    qsa('[data-freq-btn]').forEach(function (btn) {
      btn.addEventListener('click', function () {
        qsa('[data-freq-btn]').forEach(function (b) {
          b.setAttribute('aria-pressed', 'false');
          b.className = 'px-lg py-sm rounded text-on-surface hover:bg-surface-container-low font-label text-label-lg';
        });
        btn.setAttribute('aria-pressed', 'true');
        btn.className = 'px-lg py-sm rounded bg-primary text-on-primary font-label text-label-lg';
        state.frequency = btn.textContent.trim();
        syncSummary();
      });
    });

    // Cause tabs
    qsa('[data-donate-cause]').forEach(function (btn) {
      btn.addEventListener('click', function () {
        qsa('[data-donate-cause]').forEach(function (b) {
          b.className = 'px-md py-sm rounded border border-outline-variant bg-surface-container-lowest text-on-surface hover:bg-surface-container-low font-label text-label-lg';
        });
        btn.className = 'px-md py-sm rounded bg-primary text-on-primary font-label text-label-lg';
        state.cause = btn.textContent.trim();
        syncSummary();
      });
    });

    // NGO select
    var ngoSelect = document.getElementById('donate-ngo-select');
    if (ngoSelect) {
      ngoSelect.addEventListener('change', function () {
        var text = ngoSelect.options[ngoSelect.selectedIndex].text;
        state.ngo = text.split('(')[0].trim();
        syncSummary();
      });
    }

    // Amount chips
    var customAmt = document.getElementById('donate-custom-amount');
    qsa('[data-donate-amount]').forEach(function (chip) {
      chip.addEventListener('click', function () {
        qsa('[data-donate-amount]').forEach(function (c) {
          c.className = 'px-lg py-sm rounded-full border border-outline-variant bg-surface-container-lowest text-on-surface tabular-nums font-label text-label-lg';
        });
        chip.className = 'px-lg py-sm rounded-full bg-primary text-on-primary tabular-nums font-label text-label-lg';
        state.amount = parseInt(chip.getAttribute('data-donate-amount'), 10) || 2500;
        if (customAmt) customAmt.value = '';
        syncSummary();
      });
    });

    if (customAmt) {
      customAmt.addEventListener('input', function () {
        var v = parseInt(customAmt.value, 10);
        if (v > 0) {
          state.amount = v;
          qsa('[data-donate-amount]').forEach(function (c) {
            c.className = 'px-lg py-sm rounded-full border border-outline-variant bg-surface-container-lowest text-on-surface tabular-nums font-label text-label-lg';
          });
          syncSummary();
        }
      });
    }

    // Payment method selection
    qsa('[data-payment-method]').forEach(function (btn) {
      btn.addEventListener('click', function () {
        qsa('[data-payment-method]').forEach(function (b) {
          b.className = 'p-md rounded-md border border-outline-variant bg-surface-container-lowest text-left flex flex-col gap-xs';
          var title = qs('span:first-child', b);
          var sub = qs('span:last-child', b);
          if (title) title.className = 'font-title text-title-md text-on-surface';
          if (sub) sub.className = 'font-body text-body-md text-on-surface-variant';
        });
        btn.className = 'p-md rounded-md border-2 border-primary bg-primary-container text-left flex flex-col gap-xs';
        var title = qs('span:first-child', btn);
        var sub = qs('span:last-child', btn);
        if (title) title.className = 'font-title text-title-md text-primary';
        if (sub) sub.className = 'font-body text-body-md text-on-primary-container';
        state.paymentMethod = btn.getAttribute('data-payment-method');
      });
    });

    // Step 2 validation + Complete donation
    var completeBtn = document.getElementById('complete-donation-btn');
    if (completeBtn) {
      completeBtn.addEventListener('click', function () {
        var params = new URLSearchParams();
        params.set('amount', String(state.amount));
        params.set('ngo', state.ngo);
        params.set('cause', state.cause);
        window.location.href = (window.GA.success + '?') + params.toString();
      });
    }

    // Read query params from URL
    var params = new URLSearchParams(window.location.search);
    if (params.get('cause')) {
      var reqCause = params.get('cause').toLowerCase();
      qsa('[data-donate-cause]').forEach(function (btn) {
        if (btn.textContent.trim().toLowerCase() === reqCause) {
          btn.click();
        }
      });
    }
    if (params.get('ngo') && ngoSelect) {
      var reqNgo = params.get('ngo').toLowerCase();
      Array.prototype.forEach.call(ngoSelect.options, function (opt, idx) {
        if (opt.text.toLowerCase().indexOf(reqNgo) !== -1) {
          ngoSelect.selectedIndex = idx;
          state.ngo = opt.text.split('(')[0].trim();
        }
      });
    }
    if (params.get('amount')) {
      var amt = parseInt(params.get('amount'), 10);
      if (amt > 0) {
        state.amount = amt;
        var matched = false;
        qsa('[data-donate-amount]').forEach(function (chip) {
          if (parseInt(chip.getAttribute('data-donate-amount'), 10) === amt) {
            chip.click();
            matched = true;
          }
        });
        if (!matched && customAmt) {
          customAmt.value = String(amt);
        }
      }
    }
    if (params.get('step')) {
      var s = parseInt(params.get('step'), 10);
      if (s >= 1 && s <= 3) window.setStep(s);
    }

    syncSummary();
  }

  /* 5. Donation Success Page Query Hydration */
  function initDonationSuccess() {
    var amountEl = document.getElementById('receipt-amount');
    var ngoEl = document.getElementById('receipt-ngo');
    var causeEl = document.getElementById('receipt-cause');
    if (!amountEl && !ngoEl && !causeEl) return;

    var params = new URLSearchParams(window.location.search);
    if (params.get('amount') && amountEl) amountEl.textContent = formatRs(params.get('amount'));
    if (params.get('ngo') && ngoEl) ngoEl.textContent = params.get('ngo');
    if (params.get('cause') && causeEl) causeEl.textContent = params.get('cause');

    var dlBtn = document.getElementById('download-receipt-btn');
    if (dlBtn) {
      dlBtn.addEventListener('click', function () {
        window.print();
      });
    }
  }

  /* 6. Payment Page Method Tabs */
  function initPaymentPage() {
    var tabs = qsa('[data-checkout-method]');
    if (!tabs.length) return;
    var panels = qsa('[data-checkout-panel]');

    tabs.forEach(function (tab) {
      tab.addEventListener('click', function () {
        var target = tab.getAttribute('data-checkout-method');
        tabs.forEach(function (t) {
          t.setAttribute('aria-selected', 'false');
          t.className = 'p-md rounded-md border border-outline-variant bg-surface-container-lowest text-left flex flex-col gap-xs';
          var h = qs('span:first-child', t);
          var s = qs('span:last-child', t);
          if (h) h.className = 'font-title text-title-md text-on-surface';
          if (s) s.className = 'font-label text-label-sm text-on-surface-variant';
        });
        tab.setAttribute('aria-selected', 'true');
        tab.className = 'p-md rounded-md border-2 border-primary bg-primary-container text-left flex flex-col gap-xs';
        var h = qs('span:first-child', tab);
        var s = qs('span:last-child', tab);
        if (h) h.className = 'font-title text-title-md text-primary';
        if (s) s.className = 'font-label text-label-sm text-on-primary-container';

        panels.forEach(function (p) {
          if (p.getAttribute('data-checkout-panel') === target) {
            p.classList.remove('hidden');
          } else {
            p.classList.add('hidden');
          }
        });
      });
    });

    var payBtn = document.getElementById('checkout-pay-btn');
    if (payBtn) {
      payBtn.addEventListener('click', function () {
        window.location.href = window.GA.success;
      });
    }
  }

  /* 7. Filterable Grids (NGOs, Programmes, Events, Admin Tables) */
  function initSearchAndFilters() {
    var container = qs('[data-filterable-root]');
    if (!container) return;

    var searchInput = qs('[data-filter-search]', container);
    var filterButtons = qsa('[data-filter-btn]', container);
    var items = qsa('[data-filter-item]', container);
    var activeTag = 'all';

    function applyFilter() {
      var q = searchInput ? searchInput.value.trim().toLowerCase() : '';
      items.forEach(function (item) {
        var text = item.textContent.toLowerCase();
        var tags = (item.getAttribute('data-filter-tags') || '').toLowerCase();
        var matchSearch = !q || text.indexOf(q) !== -1;
        var matchTag = activeTag === 'all' || tags.indexOf(activeTag) !== -1;
        if (matchSearch && matchTag) {
          item.classList.remove('hidden');
        } else {
          item.classList.add('hidden');
        }
      });
    }

    if (searchInput) {
      var params = new URLSearchParams(window.location.search);
      if (params.get('q')) {
        searchInput.value = params.get('q');
      }
      searchInput.addEventListener('input', applyFilter);
    }

    filterButtons.forEach(function (btn) {
      btn.addEventListener('click', function () {
        activeTag = (btn.getAttribute('data-filter-btn') || 'all').toLowerCase();
        filterButtons.forEach(function (b) {
          b.setAttribute('aria-pressed', 'false');
          b.className = 'px-md py-sm rounded-full border border-outline-variant bg-surface-container-lowest text-on-surface hover:bg-surface-container-low font-label text-label-lg';
        });
        btn.setAttribute('aria-pressed', 'true');
        btn.className = 'px-md py-sm rounded-full bg-primary text-on-primary font-label text-label-lg';
        applyFilter();
      });
    });

    applyFilter();
  }

  /* 8. Gallery Filter & Lightbox Modal */
  function initGallery() {
    var filterSelect = document.getElementById('gallery-programme-filter');
    var items = qsa('[data-gallery-item]');
    if (!items.length) return;

    var modal = document.getElementById('lightbox-modal');
    var captionEl = document.getElementById('lightbox-caption');
    var counterEl = document.getElementById('lightbox-counter');
    var currentIndex = 0;

    function getVisibleItems() {
      return items.filter(function (el) { return !el.classList.contains('hidden'); });
    }

    function showSlide(index) {
      var visible = getVisibleItems();
      if (!visible.length || !modal) return;
      if (index < 0) index = visible.length - 1;
      if (index >= visible.length) index = 0;
      currentIndex = index;
      var item = visible[currentIndex];
      var cap = item.getAttribute('data-gallery-caption') || '';
      var prog = item.getAttribute('data-gallery-programme') || '';
      if (captionEl) captionEl.textContent = cap + (prog ? ' — ' + prog : '');
      if (counterEl) counterEl.textContent = 'Lightbox Preview (' + (currentIndex + 1) + ' of ' + visible.length + ')';
      modal.classList.remove('hidden');
      modal.classList.add('flex');
      document.body.classList.add('modal-open');
    }

    function closeModal() {
      if (!modal) return;
      modal.classList.add('hidden');
      modal.classList.remove('flex');
      document.body.classList.remove('modal-open');
    }

    items.forEach(function (item) {
      item.addEventListener('click', function () {
        var visible = getVisibleItems();
        var idx = visible.indexOf(item);
        showSlide(idx >= 0 ? idx : 0);
      });
    });

    if (filterSelect) {
      filterSelect.addEventListener('change', function () {
        var val = filterSelect.value.toLowerCase();
        items.forEach(function (item) {
          var prog = (item.getAttribute('data-gallery-programme') || '').toLowerCase();
          if (val === 'all' || prog.indexOf(val) !== -1) {
            item.classList.remove('hidden');
          } else {
            item.classList.add('hidden');
          }
        });
      });
    }

    var prevBtn = document.getElementById('lightbox-prev');
    var nextBtn = document.getElementById('lightbox-next');
    var closeBtn = document.getElementById('lightbox-close');
    if (prevBtn) prevBtn.addEventListener('click', function () { showSlide(currentIndex - 1); });
    if (nextBtn) nextBtn.addEventListener('click', function () { showSlide(currentIndex + 1); });
    if (closeBtn) closeBtn.addEventListener('click', closeModal);
    document.addEventListener('keydown', function (e) {
      if (!modal || modal.classList.contains('hidden')) return;
      if (e.key === 'Escape') closeModal();
      if (e.key === 'ArrowLeft') showSlide(currentIndex - 1);
      if (e.key === 'ArrowRight') showSlide(currentIndex + 1);
    });
  }

  /* 9. Help / FAQ Accordion & Search */
  function initFaqAccordion() {
    var root = document.getElementById('faq-root');
    if (!root) return;

    var items = qsa('[data-faq-item]', root);
    var searchInput = document.getElementById('faq-search');
    var catBtns = qsa('[data-faq-cat]', root);
    var activeCat = 'all';

    items.forEach(function (card) {
      var btn = qs('button', card);
      var answer = qs('[data-faq-answer]', card);
      var icon = qs('.material-symbols-outlined', btn);
      if (!btn || !answer) return;

      btn.addEventListener('click', function () {
        var expanded = btn.getAttribute('aria-expanded') === 'true';
        btn.setAttribute('aria-expanded', expanded ? 'false' : 'true');
        if (expanded) {
          answer.classList.add('hidden');
          card.classList.remove('border-primary');
          card.classList.add('border-outline-variant');
          if (icon) icon.textContent = 'expand_more';
        } else {
          answer.classList.remove('hidden');
          card.classList.remove('border-outline-variant');
          card.classList.add('border-primary');
          if (icon) icon.textContent = 'expand_less';
        }
      });
    });

    function filterFaqs() {
      var q = searchInput ? searchInput.value.trim().toLowerCase() : '';
      items.forEach(function (card) {
        var cat = (card.getAttribute('data-faq-category') || '').toLowerCase();
        var text = card.textContent.toLowerCase();
        var okCat = activeCat === 'all' || cat === activeCat;
        var okSearch = !q || text.indexOf(q) !== -1;
        card.classList.toggle('hidden', !(okCat && okSearch));
      });
    }

    if (searchInput) searchInput.addEventListener('input', filterFaqs);
    catBtns.forEach(function (btn) {
      btn.addEventListener('click', function () {
        activeCat = (btn.getAttribute('data-faq-cat') || 'all').toLowerCase();
        catBtns.forEach(function (b) {
          b.setAttribute('aria-selected', 'false');
          b.className = 'px-md py-sm min-h-[44px] rounded-full border border-outline-variant bg-surface-container-lowest text-on-surface font-label text-label-lg';
        });
        btn.setAttribute('aria-selected', 'true');
        btn.className = 'px-md py-sm min-h-[44px] rounded-full bg-primary text-on-primary font-label text-label-lg';
        filterFaqs();
      });
    });
  }

  /* 10. About Sub-page Dynamic Sections */
  function initAboutDetail() {
    var titleEl = document.getElementById('about-section-title');
    if (!titleEl) return;

    var sections = {
      'what-we-do': {
        crumb: 'About Give-AID / What We Do',
        title: 'What We Do',
        subtitle: 'Connecting Donors Directly With Audited Welfare NGOs',
        p1: 'Give-AID provides a single digital bridge between compassionate donors and verified non-profit organizations working across Pakistan in Education, Health, Food Security, and Shelter.',
        p2: 'We inspect registration records, publish annual audit summaries, and provide instant digital receipts for every Zakat, Sadqah, and general donation.'
      },
      'our-mission': {
        crumb: 'About Give-AID / Our Mission',
        title: 'Our Mission',
        subtitle: 'Making Welfare Giving Transparent Across Pakistan',
        p1: 'Our mission is to remove friction and uncertainty from charitable giving by listing verified Pakistani welfare organizations in a single, accessible directory. Donors can compare causes, verify registration numbers, and track their contributions.',
        p2: 'Every listed NGO agrees to annual financial disclosure and clear reporting on how Zakat, Sadqah, and general donations are used in Education, Food, Health, and Shelter programmes.'
      },
      'career': {
        crumb: 'About Give-AID / Career With Us',
        title: 'Career With Us',
        subtitle: 'Build Technology & Trust for Social Good',
        p1: 'Join our multidisciplinary team across Karachi, Lahore, and Islamabad working on donor transparency, NGO compliance verification, and accessible web technology.',
        p2: 'We welcome software engineers, field auditors, community coordinators, and donor support specialists committed to accountable philanthropy.'
      },
      'achievements': {
        crumb: 'About Give-AID / Our Achievements',
        title: 'Our Achievements',
        subtitle: 'Measurable Impact Backed by Audited Reports',
        p1: 'Over PKR 48.2M (sample data) disbursed across 18 verified partner NGOs, supporting solar classrooms in Tharparkar, maternal health clinics in Swat, and monthly family ration drives in Lahore.',
        p2: 'Every milestone is published openly with partner registration numbers and downloadable annual financial audits.'
      },
      'supporters': {
        crumb: 'About Give-AID / Our Supporters',
        title: 'Our Supporters',
        subtitle: 'Community Donors, Corporate Sponsors & Welfare Partners',
        p1: 'More than 14,920 individual donors and institutional partners sustain Give-AID programmes every month through recurring Sadqah and annual Zakat commitments.',
        p2: 'Partner foundations and civic organizations also sponsor platform infrastructure so maximum funds reach verified field projects.'
      },
      'read-about-us': {
        crumb: 'About Give-AID / Read About Us',
        title: 'Read About Us',
        subtitle: 'Press Coverage, Transparency Briefs & Field Stories',
        p1: 'Explore independent stories, annual impact digests, and field verification guides showing how donations translate into classrooms, rations, and medical care.',
        p2: 'Download our latest transparency summary or browse our Field Gallery to inspect live partner initiatives.'
      }
    };

    var params = new URLSearchParams(window.location.search);
    var key = params.get('section') || 'our-mission';
    var data = sections[key] || sections['our-mission'];

    var crumbEl = document.getElementById('about-section-crumb');
    var subEl = document.getElementById('about-section-subtitle');
    var p1El = document.getElementById('about-section-p1');
    var p2El = document.getElementById('about-section-p2');

      if (!titleEl.hasAttribute('data-server')) {
          if (crumbEl) crumbEl.textContent = data.crumb;
          titleEl.textContent = data.title;
          if (subEl) subEl.textContent = data.subtitle;
          if (p1El) p1El.textContent = data.p1;
          if (p2El) p2El.textContent = data.p2;
      }

    qsa('[data-about-tab]').forEach(function (link) {
      var tabKey = link.getAttribute('data-about-tab');
      if (tabKey === key) {
        link.setAttribute('aria-current', 'page');
        link.className = 'px-md py-sm min-h-[44px] flex items-center rounded bg-primary text-on-primary font-label text-label-lg';
      } else {
        link.removeAttribute('aria-current');
        link.className = 'px-md py-sm min-h-[44px] flex items-center rounded text-on-surface hover:bg-surface-container-low font-label text-label-lg';
      }
    });
  }

  /* 11. Auth & Static Demo Form Handlers */
  function initForms() {
    // Donor Login
    var loginForm = document.getElementById('donor-login-form');
    if (loginForm) {
      loginForm.addEventListener('submit', function (e) {
        e.preventDefault();
        var email = qs('input[type="email"]', loginForm);
        var pass = qs('input[type="password"]', loginForm);
        var errBox = document.getElementById('login-error-alert');
        if (!email || !email.value.trim() || !pass || pass.value.trim().length < 4) {
          if (errBox) errBox.classList.remove('hidden');
          return;
        }
        window.location.href = window.GA.dashboard;
      });
    }

    // Admin Login
    var adminLoginForm = document.getElementById('admin-login-form');
    if (adminLoginForm) {
      adminLoginForm.addEventListener('submit', function (e) {
        e.preventDefault();
        var email = qs('input[type="email"]', adminLoginForm);
        var pass = qs('input[type="password"]', adminLoginForm);
        var errBox = document.getElementById('admin-login-error');
        if (!email || !email.value.trim() || !pass || pass.value.trim().length < 4) {
          if (errBox) errBox.classList.remove('hidden');
          return;
        }
        window.location.href = window.GA.adminHome;
      });
    }

    // Register form
    var regForm = document.getElementById('donor-register-form');
    if (regForm) {
      regForm.addEventListener('submit', function (e) {
        e.preventDefault();
        window.location.href = window.GA.dashboard;
      });
    }

    // Generic demo feedback banner on forms with data-demo-form
    qsa('form[data-demo-form]').forEach(function (form) {
      form.addEventListener('submit', function (e) {
        e.preventDefault();
        var msg = form.getAttribute('data-demo-message') || 'Saved successfully (demo preview).';
        var banner = qs('[data-demo-feedback]', form);
        if (!banner) {
          banner = document.createElement('div');
          banner.setAttribute('role', 'status');
          banner.setAttribute('data-demo-feedback', 'true');
          banner.className = 'rounded bg-success-container text-on-success-container border border-success/30 px-md py-sm flex items-center gap-sm font-label text-label-lg';
          banner.innerHTML = '<span class="material-symbols-outlined text-[18px]" aria-hidden="true">check_circle</span><span></span>';
          form.prepend(banner);
        }
        qs('span:last-child', banner).textContent = msg;
        banner.classList.remove('hidden');
      });
    });
  }

  document.addEventListener('DOMContentLoaded', function () {
    initDrawers();
    initHomeQuickDonate();
    initHomeFilters();
    initDonateFlow();
    initDonationSuccess();
    initPaymentPage();
    initSearchAndFilters();
    initGallery();
    initFaqAccordion();
    initAboutDetail();
    initForms();
  });
})();
