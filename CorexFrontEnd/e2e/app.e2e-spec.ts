import { CorexTemplatePage } from './app.po';

describe('Corex App', function () {
    let page: CorexTemplatePage;

    beforeEach(() => {
        page = new CorexTemplatePage();
    });

    it('should display message saying app works', () => {
        page.navigateTo();
        expect(page.getParagraphText()).toEqual('app works!');
    });
});
